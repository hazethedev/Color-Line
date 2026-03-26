using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class BenchManager : Singleton<BenchManager>
{
    [SerializeField] private Locker[] benchSlotLockers;
    public List<BenchPlatform> benches;
    public int benchCount = 2;
    public List<BenchPlatform> availableBenches;
    [SerializeField] private InGameEventChannel inGameEventChannel;

    float spawnCooldown = 2.5f;
    float elapsedTime;
    bool allowedToSpawn = true;

    protected override void Awake()
    {
        base.Awake();

        inGameEventChannel.MoneyUpdatedEvent += OnMoneyUpdated;
        inGameEventChannel.UnlockButtonClickEvent += OnUnlockButtonClick;
    }

    void OnDestroy()
    {
        inGameEventChannel.MoneyUpdatedEvent -= OnMoneyUpdated;
        inGameEventChannel.UnlockButtonClickEvent -= OnUnlockButtonClick;
    }

    void OnMoneyUpdated(int updatedAmount)
    {
        foreach (Locker benchSlot in benchSlotLockers)
        {
            benchSlot.lockButton.interactable = GameManager.Instance.currentMoney >= GameManager.Instance.settings.benchSlotUnlockPrice;
        }
    }

    void OnUnlockButtonClick(Locker benchSlot)
    {
        foreach (Locker benchSlot_listElement in benchSlotLockers)
        {
            benchSlot_listElement.lockButton.interactable = GameManager.Instance.currentMoney >= GameManager.Instance.settings.benchSlotUnlockPrice;
        }
    }

    void Start()
    {
        benches = new List<BenchPlatform>();
        availableBenches = new List<BenchPlatform>();

        int index = 0;
        foreach (Locker benchSlot in benchSlotLockers)
        {
            benchSlot.id = index;

            BenchPlatform bench = new BenchPlatform(index, benchSlot.transform);
            benches.Insert(index, bench);
            index++;
        }

        foreach (Locker benchSlot in benchSlotLockers)
        {
            benchSlot.lockButton.interactable = GameManager.Instance.currentMoney >= GameManager.Instance.settings.benchSlotUnlockPrice;
        }

        foreach (Locker benchSlot in benchSlotLockers)
        {
            BenchSlotData benchSlotData = JSONDataManager.Instance.data.benchSlotDatas.Find(benchSlotData => benchSlotData.id == benchSlot.id);

            if (benchSlotData != null && benchSlotData.isUnlocked)
            {
                benchSlot.isUnlocked = true;
                availableBenches.Add(benches[benchSlot.id]);
            }
            else
            {
                Vector3 rot = benches[benchSlot.id].self.localRotation.eulerAngles;
                rot.x += 180f;
                benches[benchSlot.id].self.localRotation = Quaternion.Euler(rot);
            }
        }
    }

    void Update()
    {
        if (availableBenches.TrueForAll(bench => bench.isEmpty) && allowedToSpawn && GameManager.Instance.currentMoney < GameManager.Instance.buyPrice)
        {
            Utils.WithCooldown(spawnCooldown, ref elapsedTime, HandleSpawnStickman);
        }
    }

    void HandleSpawnStickman()
    {
        BenchPlatform availableBench = availableBenches.Find(bench => bench.isEmpty);
        if (availableBench != null)
        {
            Snapper benchSnapper = availableBench.self.GetComponent<Snapper>();
            GameObject stickmanGO = ObjectPooler.Instance.SpawnFromPool("stickman", benchSnapper.snapPoint, Quaternion.identity, false);
            availableBench.Set(stickmanGO.transform);
            StickmanController stickman = stickmanGO.GetComponent<StickmanController>();

            int randomMatId = Random.Range(0, MaterialProvider.Instance.inGameMaterials.Count);
            stickman.SetMaterial(randomMatId);

            stickman.transform.DOPunchScale(Vector3.one * .25f, .5f)
                .OnStart(() =>
                {
                    stickman.enabled = false;
                    stickman.ChangeLevel(GameManager.Instance.spawnLevel, LevelChangeMode.Assign);
                    stickman.SetSnapPoint(benchSnapper.snapPoint);
                    stickmanGO.SetActive(true);

                    Vector3 particlePos = benchSnapper.snapPoint;
                    particlePos.y += 2f;
                    ParticleSystem spawnParticle = ObjectPooler.Instance.SpawnFromPool("spawnParticle", particlePos, Quaternion.Euler(-90f, 0f, 0f)).GetComponent<ParticleSystem>();
                    StartCoroutine(PushTheParticleToQueueAfterPlay(spawnParticle, "spawnParticle"));
                })
                .OnComplete(() =>
                {
                    stickman.enabled = true;
                });
        }
    }

    IEnumerator PushTheParticleToQueueAfterPlay(ParticleSystem particle, string particleObjectPoolTag)
    {
        particle.Play();
        yield return Utils.GetWaitForSeconds(particle.main.duration);
        ObjectPooler.Instance.PushToQueue(particleObjectPoolTag, particle.gameObject);
    }

    public bool Has(Snapper snapper)
    {
        return availableBenches.Find(bench => bench.self.GetComponent<Snapper>() == snapper) != null;
    }

    public bool TryGetBench(Snapper snapper, out BenchPlatform bench)
    {
        BenchPlatform reqBench = availableBenches.Find(bench => bench.self.GetComponent<Snapper>() == snapper);

        bench = reqBench;

        return reqBench != null;
    }

    public int GetIndexFromRetained(Transform t)
    {
        BenchPlatform bench = availableBenches.Find(bench => bench.retained == t);

        return bench == null ? -1 : bench.index;
    }

    public void SwitchStickmans(int draggingIndex, int staticIndex)
    {
        if (availableBenches.Count - 1 < draggingIndex || availableBenches.Count - 1 < staticIndex || draggingIndex == staticIndex)
            return;

        BenchPlatform draggingBench = availableBenches.Find(bench => bench.index == draggingIndex);
        BenchPlatform staticBench = availableBenches.Find(bench => bench.index == staticIndex);

        StickmanController staticStickman = staticBench.Pop().GetComponent<StickmanController>();
        StickmanController draggingStickman = draggingBench.Pop().GetComponent<StickmanController>();

        staticBench.Set(draggingStickman.transform);
        draggingStickman.SetSnapPoint(staticBench.self.GetComponent<Snapper>().snapPoint);

        draggingBench.Set(staticStickman.transform);
        staticStickman.transform.DOMove(draggingBench.self.GetComponent<Snapper>().snapPoint, .25f)
            .OnStart(() =>
            {
                staticStickman.SetSnapPoint(draggingBench.self.GetComponent<Snapper>().snapPoint);
            });
    }

    public void AddBench(Transform t)
    {
        BenchPlatform bench = benches.Find(b => b.self == t);

        if (bench != null && !availableBenches.Exists(b => b == bench))
        {
            availableBenches.Add(bench);
            JSONDataManager.Instance.data.benchSlotDatas.Add(new BenchSlotData() { id = bench.index, isUnlocked = true });
            JSONDataManager.Instance.SaveData();
        }
    }
}

[System.Serializable]
public class BenchPlatform
{
    public int index;
    public Transform self;
    public Transform retained = null;
    public bool isEmpty => retained == null;

    public BenchPlatform(int index, Transform self)
    {
        this.index = index;
        this.self = self;
    }

    public void Set(Transform t)
    {
        t.parent = self;
        retained = t;
    }

    public Transform Get()
    {
        return retained;
    }

    public Transform Pop()
    {
        Transform t = retained;
        retained.parent = null;
        retained = null;

        return t;
    }
}
