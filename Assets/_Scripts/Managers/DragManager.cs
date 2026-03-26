using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class DragManager : Singleton<DragManager>
{
    [SerializeField] private InGameEventChannel inGameEventChannel;
    [SerializeField] private GameObject binUI;

    [SerializeField] private SpriteRenderer[] arrowSprites;
    Sequence sequence;

    StickmanController selected;
    LaneController currentOverLane;
    bool currentOverLaneTriggeredOnce = false;
    Vector3 selectedSnapPoint;
    bool isOnBinUI = false;

    protected override void Awake()
    {
        base.Awake();

        inGameEventChannel.DragStartEvent += OnDragStart;
        inGameEventChannel.DragEvent += OnDrag;
        inGameEventChannel.DragEndEvent += OnDragEnd;
        inGameEventChannel.SnappedEvent += OnSnapped;
    }

    void OnDestroy()
    {
        inGameEventChannel.DragStartEvent -= OnDragStart;
        inGameEventChannel.DragEvent -= OnDrag;
        inGameEventChannel.DragEndEvent -= OnDragEnd;
        inGameEventChannel.SnappedEvent -= OnSnapped;
    }

    void OnDragStart(StickmanController stickman)
    {
        selected = stickman;
        selectedSnapPoint = stickman.snapPoint;
        selected.laneCatcher.enabled = true;
    }

    void OnDrag(StickmanController stickman)
    {
        if (Utils.IsOverUI(binUI))
        {
            isOnBinUI = true;
            binUI.transform.localScale = Vector3.one * 1.25f;
            selected.SetSnapPoint(CameraController.Instance.cam.ScreenToWorldPoint(binUI.transform.position));
        }
        else
        {
            isOnBinUI = false;
            binUI.transform.localScale = Vector3.one;
            selected.SetSnapPoint(selectedSnapPoint);
        }

        if (!isOnBinUI)
        {
            if (selected.laneCatcher.hitTransform)
            {
                if (selected.laneCatcher.hitTransform.TryGetComponent(out Snapper snapper))
                {
                    if (snapper.TryGetComponent(out LaneController lane))
                    {
                        if (currentOverLane == lane)
                        {
                            if (!currentOverLaneTriggeredOnce)
                            {
                                currentOverLaneTriggeredOnce = true;
                                OnLaneOverOnce();
                            }
                        }
                        else
                        {
                            StopSequence();
                            currentOverLane = lane;
                            currentOverLaneTriggeredOnce = false;
                        }
                    }
                    else
                    {
                        StopSequence();
                        currentOverLane = null;
                        currentOverLaneTriggeredOnce = false;
                    }
                }
            }
        }
    }

    void OnDragEnd(StickmanController stickman)
    {
        if (!selected)
            return;

        StopSequence();

        selected.laneCatcher.enabled = false;

        if (isOnBinUI)
        {
            Vector3 stickmanInitScale = stickman.transform.localScale;
            stickman.transform.DOScale(Vector3.zero, .1f)
                .OnStart(() =>
                {
                    stickman.enabled = false;
                })
                .OnComplete(() =>
                {
                    stickman.gameObject.SetActive(false);
                    stickman.transform.localScale = stickmanInitScale;
                    GameManager.Instance.RemoveStickman(stickman);
                    stickman.enabled = true;
                });
        }
        else
        {
            if (selected.laneCatcher.hitTransform)
            {
                if (selected.laneCatcher.hitTransform.TryGetComponent(out Snapper snapper))
                {
                    if (snapper.TryGetComponent(out LaneController lane))
                    {
                        stickman.SetSnapPoint(snapper.snapPoint, !snapper.lockAfterSnap);
                    }
                    else
                    {
                        if (BenchManager.Instance.TryGetBench(snapper, out BenchPlatform bench))
                        {
                            if (bench.isEmpty)
                            {
                                selected.SetSnapPoint(snapper.snapPoint, !snapper.lockAfterSnap);
                            }
                            else
                            {
                                if (stickman != bench.retained.GetComponent<StickmanController>())
                                {
                                    if (GameManager.Instance.CanEvolve(bench.retained.GetComponent<StickmanController>(), stickman))
                                    {
                                        stickman.SetSnapPoint(snapper.snapPoint);
                                        stickman.transform.DOScale(Vector3.zero, .25f)
                                            .OnComplete(() =>
                                            {
                                                StickmanController evolved = bench.retained.GetComponent<StickmanController>();
                                                evolved.ChangeLevel(stickman.level, LevelChangeMode.Add);
                                                stickman.gameObject.SetActive(false);
                                                Taptic.Light();
                                                StartCoroutine(PushParticleToQueueAfterPlay(evolved.transform.position));
                                                //stickman.transform.localScale = Vector3.one;
                                                GameManager.Instance.RemoveStickman(stickman);
                                            });
                                    }
                                    else
                                    {
                                        int draggingIndex = BenchManager.Instance.GetIndexFromRetained(stickman.transform);
                                        BenchManager.Instance.SwitchStickmans(draggingIndex, bench.index);
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        isOnBinUI = false;
        binUI.transform.localScale = Vector3.one;

        selected = null;
    }

    IEnumerator PushParticleToQueueAfterPlay(Vector3 position)
    {
        GameObject particleGO = ObjectPooler.Instance
            .SpawnFromPool("levelUpParticle", Vector3.zero, Quaternion.Euler(new Vector3(-90f, 0f, 0f)), false);
        ParticleSystem particle = particleGO.GetComponent<ParticleSystem>();
        particle.transform.position = position;
        particleGO.SetActive(true);
        particle.Play();

        yield return Utils.GetWaitForSeconds(1f);

        ObjectPooler.Instance.PushToQueue("levelUpParticle", particleGO);
    }

    void OnSnapped(StickmanController stickman)
    {
        if (stickman.laneCatcher.hitTransform && stickman.laneCatcher.hitTransform.TryGetComponent(out LaneController lane))
        {
            Taptic.Light();
            stickman.SetLane(lane);
            lane.AddRunner(stickman, false);
            BenchManager.Instance.availableBenches.Find(bench => bench.retained == stickman.transform).Pop();
            GameManager.Instance.inGameEventChannel.RaiseSnappedOnLaneEvent(stickman, lane);
        }
    }

    void OnLaneOverOnce()
    {
        Vector3 snapPoint = currentOverLane.GetComponent<Snapper>().snapPoint;
        snapPoint.z += 5f;
        arrowSprites[0].transform.parent.position = snapPoint;

        float animationLifetime = 1f;
        float delay = .0f;

        float timePosition = 0f;
        int index = 0;

        float startAlphaValue = .59f;
        float endAlphaValue = .0f;


        sequence = DOTween.Sequence();

        foreach (SpriteRenderer arrowSprite in arrowSprites)
        {
            Tween fadeTween = DOVirtual.Float(startAlphaValue, endAlphaValue, animationLifetime, (floatValue) =>
            {
                Color color = arrowSprite.color;
                color.a = floatValue;

                arrowSprite.color = color;
            });

            Tween moveTween = arrowSprite.transform
                .DOLocalMoveZ(6f, animationLifetime)
                .SetEase(Ease.Linear);

            timePosition = animationLifetime * ((float)index++ / arrowSprites.Length);

            sequence.Insert(timePosition, moveTween)
                    .Insert(timePosition, fadeTween);
        }

        sequence.SetLoops(-1)
            .SetDelay(delay)
            .OnStepComplete(() =>
            {
                foreach (SpriteRenderer arrowSprite in arrowSprites)
                {
                    Color color = arrowSprite.color;
                    color.a = .0f;

                    arrowSprite.color = color;
                    arrowSprite.transform.localPosition = new Vector3(0f, 0.51f, 0f);
                }
            });
    }

    void StopSequence()
    {
        if (sequence != null)
        {
            sequence.Kill();

            foreach (SpriteRenderer arrowSprite in arrowSprites)
            {
                Color color = arrowSprite.color;
                color.a = .0f;

                arrowSprite.color = color;
                arrowSprite.transform.localPosition = new Vector3(0f, 0.51f, 0f);
            }
            sequence = null;
        }
    }
}
