using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using DG.Tweening;

public class StickmanController : Draggable
{
    [SerializeField] private SkinnedMeshRenderer skinnedMeshRenderer;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private Transform targetIndicatorRef;
    [SerializeField] private TargetObject targetIndicatorObject;
    [SerializeField] private Collider enemyTrigger;
    [SerializeField] private ParticleSystem dissolveParticle;
    [SerializeField] private Transform stickman;
    [SerializeField] private Animator _stickmanAnimator;
    [SerializeField] private Transform enemyStickmanParent;
    [SerializeField] private Animator enemyAnimator;
    [SerializeField] private List<EnemyStickmanLevel> enemyLevels;
    public Transform moneyImageRef;

    public float scaleFactorPerLevel = .075f;

    public Transform TargetIndicatorRef => targetIndicatorRef;
    public Vector3 targetIndicatorRefOffset;

    public int level;
    public LaneCatcher laneCatcher;
    public float forwardSpeed;

    public StickmanState state { get; private set; }
    public int inGameMaterialId { get; private set; }
    public bool isEnemy { get; private set; }
    public StickmanController frontEnemy { get; private set; }
    public StickmanController frontAlly { get; private set; }
    public bool UIEnabled { get; private set; } = false;
    public bool isDissolving { get; private set; }
    public bool isFirstEnemy = false;

    public LaneController currentLane { get; private set; }
    float levelIncrementCooldown = 1.5f;
    float levelIncrementElapsedTime;
    float levelIncrementInitElapsedTime = .1f;

    float fightCooldown = 1f;
    float fightElapsedTime;

    Transform _transform;
    public Vector3 targetScale { get; set; } = Vector3.one;

    public TextMeshProUGUI indicatorLevelText => targetIndicatorObject.indicator.text;

    #region Animations
    private static readonly string IDLE = "_idle";
    private static readonly string RUN = "_run";
    private static readonly string HANG = "_hang";
    private static readonly string FALL = "_fall";
    private static readonly string GROUNDED = "_grounded";
    private static readonly string FIGHT = "_fight";
    private static readonly string DEAD = "_die";
    private static readonly string JUMP_ATTACK = "_jumpAttack";
    private static readonly string JUMP = "_jump";
    #endregion

    void Awake()
    {
        _transform = transform;
    }

    protected override void Start()
    {
        base.Start();

        targetIndicatorRefOffset = targetIndicatorRef.localPosition;
        levelIncrementElapsedTime = levelIncrementInitElapsedTime;
    }

    IEnumerator RunDelayed()
    {
        yield return Utils.GetWaitForSeconds(.5f);
        Run();
    }

    void Update()
    {
        if (frontAlly && frontAlly.state == StickmanState.Dead && state != StickmanState.Run)
        {
            frontAlly = null;
            StartCoroutine(RunDelayed());
        }

        if (!isEnemy)
        {
            stickman.localScale = Vector3.Lerp(stickman.localScale, targetScale, 20f * Time.deltaTime);
        }
    }

    void FixedUpdate()
    {
        if (state == StickmanState.Run)
        {
            _rigidbody.velocity = forwardSpeed * Vector3.forward;

            if (!isEnemy)
            {
                if (currentLane && currentLane.inGameMaterialId.Equals(inGameMaterialId))
                {
                    isDissolving = false;
                    Utils.WithCooldownPassOneParam(levelIncrementCooldown, ref levelIncrementElapsedTime, 1, Grow);
                }
                else
                {
                    isDissolving = true;
                    if (!dissolveParticle.isPlaying)
                    {
                        dissolveParticle.Play();
                    }
                    Utils.WithCooldownPassOneParam(levelIncrementCooldown, ref levelIncrementElapsedTime, 1, Melt);
                }
            }
        }
        else if (state == StickmanState.Idle)
        {
            _rigidbody.velocity = Vector3.zero;
        }
        else if (state == StickmanState.Fight)
        {
            _rigidbody.velocity = Vector3.zero;
        }
        else if (state == StickmanState.JumpAttack)
        {
            _rigidbody.velocity = Vector3.zero;
        }
    }

    public void Run()
    {
        // _rigidbody null geliyor??? niye??
        GetComponent<Rigidbody>().isKinematic = false;
        ChangeState(StickmanState.Run);
    }

    public void Stop()
    {
        ChangeState(StickmanState.Idle);
    }

    public void Fight()
    {
        ChangeState(StickmanState.Fight);
    }

    public void Jump()
    {
        ChangeState(StickmanState.Jump);
    }

    public void JumpAttack()
    {
        ChangeState(StickmanState.JumpAttack);
    }

    public void Kill()
    {
        enemyTrigger.enabled = false;
        _rigidbody.isKinematic = true;
        ChangeState(StickmanState.Dead);
        targetIndicatorObject.Remove();
        ChangeLevel(0);
        StartCoroutine(DisappearDelayed());
    }

    IEnumerator DisappearDelayed()
    {
        yield return Utils.GetWaitForSeconds(2f);
        ResetAll();
        ObjectPooler.Instance.PushToQueue("stickman", gameObject);
    }

    public void SetMaterial(int inGameMaterialId)
    {
        this.inGameMaterialId = inGameMaterialId;
        Material material = MaterialProvider.Instance.GetMaterial(inGameMaterialId).stickmanMaterial;
        skinnedMeshRenderer.material = material;
        dissolveParticle.GetComponent<ParticleSystemRenderer>().material = material;
    }

    public void SetLane(LaneController lane)
    {
        currentLane = lane;
        enemyTrigger.enabled = true;
    }

    public void AsEnemy(int level)
    {
        stickman.gameObject.SetActive(false);
        enemyStickmanParent.gameObject.SetActive(true);
        isDraggable = false;
        isEnemy = true;
        forwardSpeed = -forwardSpeed;
        Quaternion rotation = _parent.rotation;
        rotation.y += 180f;
        _parent.rotation = rotation;

        AssignLevelAsEnemy(level);
    }

    public void ResetAll()
    {
        stickman.gameObject.SetActive(true);
        enemyStickmanParent.gameObject.SetActive(false);
        enemyLevels.ForEach(enemyLevel => enemyLevel.variant.SetActive(false));
        enemyLevels[0].variant.SetActive(true);
        enemyTrigger.enabled = false;
        ChangeState(StickmanState.Idle);
        level = 0;
        inGameMaterialId = -1;
        currentLane = null;
        isEnemy = false;
        isDraggable = true;
        forwardSpeed = Mathf.Abs(forwardSpeed);
        _parent.rotation = Quaternion.identity;
        UIEnabled = false;
        targetIndicatorRef.localPosition = targetIndicatorRefOffset;

        _parent.rotation = Quaternion.identity;
    }

    public void RemoveUI()
    {
        targetIndicatorObject.Remove();
    }

    protected override void OnDragStart()
    {
        base.OnDragStart();
        Taptic.Light();
        GameManager.Instance.inGameEventChannel.RaiseDragStartEvent(this);
        ChangeState(StickmanState.Hang);
    }

    protected override void OnDrag()
    {
        base.OnDrag();
        GameManager.Instance.inGameEventChannel.RaiseDragEvent(this);
    }

    protected override void OnDragEnd()
    {
        base.OnDragEnd();
        GameManager.Instance.inGameEventChannel.RaiseDragEndEvent(this);
        ChangeState(StickmanState.Fall);
    }

    protected override void OnSnapped()
    {
        base.OnSnapped();
        
        isDraggable = false;
        ChangeState(StickmanState.Grounded);
        if (gameObject.activeSelf)
        {
            StartCoroutine(SnapAfterJumpDown());
        }
        //GameManager.Instance.inGameEventChannel.RaiseSnappedEvent(this);
    }

    IEnumerator SnapAfterJumpDown()
    {
        yield return Utils.GetWaitForSeconds(1f);

        ChangeState(StickmanState.Idle);
        GameManager.Instance.inGameEventChannel.RaiseSnappedEvent(this);
        isDraggable = true;
    }

    public void ChangeLevel(int level, LevelChangeMode changeMode = LevelChangeMode.Assign)
    {
        if (!UIEnabled)
        {
            targetIndicatorObject.Init();
            UIEnabled = true;
        }

        if (changeMode == LevelChangeMode.Assign)
        {
            this.level = level;
        }
        else if (changeMode == LevelChangeMode.Add)
        {
            this.level += level;
        }

        if (!isEnemy)
        {
            targetScale = Vector3.one + (scaleFactorPerLevel * this.level * Vector3.one);
        }

        indicatorLevelText.text = "Lvl " + this.level.ToString();
    }

    void AssignLevelAsEnemy(int level)
    {
        if (!UIEnabled)
        {
            targetIndicatorObject.Init();
            UIEnabled = true;
        }

        this.level = level;

        GameObject variantToSetActive = null;
        if (this.level < 5)
        {
            variantToSetActive = enemyLevels.Find(enemyLevel => enemyLevel.level == 1).variant;
        }
        else if (this.level >= 3 && this.level < 6)
        {
            variantToSetActive = enemyLevels.Find(enemyLevel => enemyLevel.level == 2).variant;
        }
        else if (this.level >= 6 && this.level < 9)
        {
            variantToSetActive = enemyLevels.Find(enemyLevel => enemyLevel.level == 3).variant;
        }
        else if (this.level >= 9 && this.level < 12)
        {
            variantToSetActive = enemyLevels.Find(enemyLevel => enemyLevel.level == 4).variant;
        }
        else if (this.level >= 12 && this.level < 15)
        {
            variantToSetActive = enemyLevels.Find(enemyLevel => enemyLevel.level == 5).variant;
        }
        else
        {
            variantToSetActive = enemyLevels.Find(enemyLevel => enemyLevel.level == 6).variant;
        }

        enemyLevels.ForEach(enemyLevel => enemyLevel.variant.SetActive(false));
        variantToSetActive.SetActive(true);

        indicatorLevelText.text = "Lvl " + this.level.ToString();
    }

    void Grow(int amount)
    {
        StartCoroutine(PushParticleToQueueAfterPlay(_transform.position));
        ChangeLevel(amount, LevelChangeMode.Add);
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

    void Melt(int amount)
    {
        if (level == 1)
        {
            dissolveParticle.Stop();
            Kill();
        }
        else
        {
            ChangeLevel(-amount, LevelChangeMode.Add);
        }
    }

    public void ChangeState(StickmanState state)
    {
        if (this.state == state)
            return;

        StickmanState prev = this.state;
        this.state = state;

        HandleAnim();
        GameManager.Instance.inGameEventChannel.RaiseStickmanStateChangedEvent(this, this.state, prev);
    }

    void HandleAnim()
    {
        if (!isEnemy)
        {
            switch (state)
            {
                case StickmanState.Idle:
                    _stickmanAnimator.SetTrigger(IDLE);
                    break;
                case StickmanState.Run:
                    _stickmanAnimator.SetTrigger(RUN);
                    break;
                case StickmanState.Hang:
                    _stickmanAnimator.SetTrigger(HANG);
                    break;
                case StickmanState.Fall:
                    _stickmanAnimator.SetTrigger(FALL);
                    break;
                case StickmanState.Fight:
                    _stickmanAnimator.SetTrigger(FIGHT);
                    break;
                case StickmanState.Dead:
                    _stickmanAnimator.SetTrigger(DEAD);
                    break;
                case StickmanState.JumpAttack:
                    _stickmanAnimator.SetTrigger(JUMP_ATTACK);
                    break;
            }
        }
        else
        {
            switch (state)
            {
                case StickmanState.Idle:
                    enemyAnimator.SetTrigger(IDLE);
                    break;
                case StickmanState.Run:
                    enemyAnimator.SetTrigger(RUN);
                    break;
                case StickmanState.Fight:
                    enemyAnimator.SetTrigger(FIGHT);
                    break;
                case StickmanState.Dead:
                    enemyAnimator.SetTrigger(DEAD);
                    break;
                case StickmanState.JumpAttack:
                    enemyAnimator.SetTrigger(JUMP_ATTACK);
                    break;
                case StickmanState.Jump:
                    enemyAnimator.SetTrigger(JUMP);
                    break;
            }
        }
    }

    #region Enemy Trigger Events

    public void OnEnemyTriggerEnter(StickmanController enemy)
    {
        if (enemy.state == StickmanState.Dead || state == StickmanState.Dead)
            return;

        if (!frontEnemy && enemy.state != StickmanState.Fight)
        {
            frontEnemy = enemy;

            if (runAfterDelayCoroutine != null)
            {
                StopCoroutine(runAfterDelayCoroutine);
                runAfterDelayCoroutine = null;
            }

            Sequence sequence = DOTween.Sequence();
            float sequenceDuration = .5f;

            Tween thisTargetIndicatorLocalMoveXTween = targetIndicatorRef.DOLocalMoveX(targetIndicatorRef.localPosition.x - 2f, sequenceDuration);
            Tween thisTargetIndicatorLocalMoveYTween = targetIndicatorRef.DOLocalMoveY(targetIndicatorRef.localPosition.y - 1f, sequenceDuration);

            Stop();
            enemy.Stop();

            Tween enemyTargetIndicatorLocalMoveXTween = enemy.TargetIndicatorRef.DOLocalMoveX(enemy.TargetIndicatorRef.localPosition.x - 2f, sequenceDuration);
            Tween enemyTargetIndicatorLocalMoveYTween = enemy.TargetIndicatorRef.DOLocalMoveY(enemy.TargetIndicatorRef.localPosition.y + 1f, sequenceDuration);

            Fight();
            enemy.Fight();

            sequence.Join(thisTargetIndicatorLocalMoveXTween).Join(thisTargetIndicatorLocalMoveYTween)
                .Join(enemyTargetIndicatorLocalMoveXTween).Join(enemyTargetIndicatorLocalMoveYTween);
        }

        
    }

    public void OnEnemyTriggerStay(StickmanController enemy)
    {
        if (enemy.state == StickmanState.Dead || state == StickmanState.Dead)
            return;

        Utils.WithCooldown(fightCooldown, ref fightElapsedTime,
            action: () =>
            {
                if (level == 1 && enemy.level == 1)
                {
                    Kill();
                    enemy.Kill();
                    frontEnemy = null;
                }
                else if (level == 1 && enemy.level > 1)
                {
                    Kill();
                    enemy.ChangeLevel(-1, LevelChangeMode.Add);
                    enemy.TargetIndicatorRef.DOLocalMove(enemy.targetIndicatorRefOffset, .25f);
                    enemy.runAfterDelayCoroutine = StartCoroutine(enemy.RunAfterDelay());
                }
                else if (level > 1 && enemy.level == 1)
                {
                    enemy.Kill();
                    frontEnemy = null;
                    ChangeLevel(-1, LevelChangeMode.Add);
                    targetIndicatorRef.DOLocalMove(targetIndicatorRefOffset, .25f);
                    runAfterDelayCoroutine = StartCoroutine(RunAfterDelay());
                }
                else
                {
                    enemy.ChangeLevel(-1, LevelChangeMode.Add);
                    ChangeLevel(-1, LevelChangeMode.Add);
                }

                GameManager.Instance.OnEnemyLevelDecrease(this, enemy);
            });
    }

    public void OnEnemyTriggerExit(StickmanController enemy)
    {

    }

    public void OnAllyTriggerEnter(StickmanController stickman)
    {
        if (!frontAlly)
        {
            frontAlly = stickman;
        }

        Stop();
    }

    public void OnAllyTriggerStay(StickmanController stickman)
    {
        
    }

    public void OnAllyTriggerExit(StickmanController stickman)
    {
        Run();
    }

    #endregion

    public Coroutine runAfterDelayCoroutine;
    IEnumerator RunAfterDelay()
    {
        Stop();
        yield return Utils.GetWaitForSeconds(.8f);
        Run();

        runAfterDelayCoroutine = null;
    }
}

public enum StickmanState
{
    Idle,
    Run,
    Hang,
    Fall,
    JumpAttack,
    Grounded,
    Fight,
    Dead,
    Jump,
}

public enum LevelChangeMode
{
    Assign,
    Add,
}

[System.Serializable]
public class EnemyStickmanLevel
{
    public int level;
    public GameObject variant;
}
