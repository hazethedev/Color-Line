using System.Collections;
using System.Collections.Generic;

using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class UIManager : Singleton<UIManager>
{
    [Header("Screens")]
    [SerializeField] private RectTransform inGameScreen;
    [SerializeField] private RectTransform startScreen;
    [SerializeField] private RectTransform winScreen;
    [SerializeField] private RectTransform loseScreen;

    [Space(5)]

    [Header("Texts")]
    [SerializeField] private TextMeshProUGUI inGameScreen_CollectibleText;
    [SerializeField] private TextMeshProUGUI inGameScreen_LevelText;
    [SerializeField] private TextMeshProUGUI startScreen_LevelText;
    [SerializeField] private TextMeshProUGUI startScreen_CollectibleText;
    [SerializeField] private Image winScreen_LevelEndMoneyImage;
    [SerializeField] private TextMeshProUGUI winScreen_LevelEndMoneyText;
    [SerializeField] private TextMeshProUGUI winScreen_CollectibleText;



    [Header("Images")]
    [SerializeField] private Transform tapToStartImage;
    [SerializeField] private List<GameObject> lights;
    [SerializeField] private RectTransform winScreen_moneyImageRef;

    [Space(5)]
    [Header("Lights")]
    [SerializeField] private RectTransform winScreenLight;
    [SerializeField] private RectTransform loseScreenLight;

    [Space(5)]
    [Header("LevelEnd")]
    [SerializeField] private RectTransform winScreen_incomeBG;
    [SerializeField] private Button nextButton;
    [SerializeField] private Button retryButton;

    [Space(5)]
    [Header("Target Indicators")]
    [SerializeField] private RectTransform targetIndicatorsParent;
    //[SerializeField] private TargetIndicator targetIndicatorPrefab;
    public List<TargetIndicator> targetIndicators = new List<TargetIndicator>();

    [Space(5)]

    [Header("Wall Health Bars")]
    [SerializeField] private Image playerWallHealthBarFiller;
    [SerializeField] private Image enemyWallHealthBarFiller;
    [SerializeField] private Image playerWallHealthBarFillerWhite;
    [SerializeField] private Image enemyWallHealthBarFillerWhite;
    [SerializeField] private Image playerWallHealthBarFillerGrey;
    [SerializeField] private Image enemyWallHealthBarFillerGrey;

    [Space(5)]
    [Header("Incrementals")]
    [Header("Income")]
    [SerializeField] private GameObject incomeIncrementEnable;
    [SerializeField] private TextMeshProUGUI incomeIncrementEnable_LevelText;
    [SerializeField] private TextMeshProUGUI incomeIncrementEnable_MoneyText;

    [SerializeField] private GameObject incomeIncrementDisable;
    [SerializeField] private TextMeshProUGUI incomeIncrementDisable_LevelText;
    [SerializeField] private TextMeshProUGUI incomeIncrementDisable_MoneyText;

    [Header("Wall Health")]
    [SerializeField] private GameObject wallHealthIncrementEnable;
    [SerializeField] private TextMeshProUGUI wallHealthIncrementEnable_LevelText;
    [SerializeField] private TextMeshProUGUI wallHealthIncrementEnable_MoneyText;

    [SerializeField] private GameObject wallHealthIncrementDisable;
    [SerializeField] private TextMeshProUGUI wallHealthIncrementDisable_LevelText;
    [SerializeField] private TextMeshProUGUI wallHealthIncrementDisable_MoneyText;

    [Header("Spawn Level")]
    [SerializeField] private GameObject spawnLevelIncrementEnable;
    [SerializeField] private TextMeshProUGUI spawnLevelIncrementEnable_LevelText;
    [SerializeField] private TextMeshProUGUI spawnLevelIncrementEnable_MoneyText;

    [SerializeField] private GameObject spawnLevelIncrementDisable;
    [SerializeField] private TextMeshProUGUI spawnLevelIncrementDisable_LevelText;
    [SerializeField] private TextMeshProUGUI spawnLevelIncrementDisable_MoneyText;

    [Space(5)]

    [SerializeField] private Button buyButton;

    [SerializeField] private Transform[] moneyImageAnimRefs;

    [Header("Event Channels")]
    [SerializeField] private InGameEventChannel inGameEventChannel;

    protected override void Awake()
    {
        base.Awake();

        inGameEventChannel.GameStartedEvent += OnGameStarted;
        inGameEventChannel.LevelStartedEvent += OnLevelStarted;
        inGameEventChannel.LevelAccomplishedEvent += OnLevelAccomplished;
        inGameEventChannel.LevelFailedEvent += OnLevelFailed;
        inGameEventChannel.MoneyUpdatedEvent += OnMoneyUpdated;

        inGameEventChannel.PlayerWallHealthChangedEvent += OnPlayerWallHealthChanged;
        inGameEventChannel.EnemyWallHealthChangedEvent += OnEnemyWallHealthChanged;
        inGameEventChannel.EnemyLevelDecreasedEvent += OnEnemyLevelDecreased;
    }

    void OnDestroy()
    {
        inGameEventChannel.GameStartedEvent -= OnGameStarted;
        inGameEventChannel.LevelStartedEvent -= OnLevelStarted;
        inGameEventChannel.LevelAccomplishedEvent -= OnLevelAccomplished;
        inGameEventChannel.LevelFailedEvent -= OnLevelFailed;
        inGameEventChannel.MoneyUpdatedEvent -= OnMoneyUpdated;

        inGameEventChannel.PlayerWallHealthChangedEvent -= OnPlayerWallHealthChanged;
        inGameEventChannel.EnemyWallHealthChangedEvent -= OnEnemyWallHealthChanged;
        inGameEventChannel.EnemyLevelDecreasedEvent -= OnEnemyLevelDecreased;
    }

    void OnEnemyLevelDecreased(StickmanController ally, StickmanController enemy)
    {
        // posx: 579.7 posy: 1472.3 scale: 1.39

        int income = GameManager.Instance.incomePerPunch;

        //GameObject moneyImageGO = ObjectPooler.Instance.SpawnFromPool("moneyImage", Vector3.zero, Quaternion.identity, false);
        //moneyImageGO.transform.localScale = Vector3.one;
        //moneyImageGO.transform.position = CameraController.Instance.cam.WorldToScreenPoint(ally.moneyImageRef.position);

        //Sequence sequence = DOTween.Sequence();

        //Tween moveUpTween = moneyImageGO.transform.DOLocalMoveY(moneyImageGO.transform.localPosition.y + 100f, .25f);
        //Tween moveToMoneyBGTween = moneyImageGO.transform.DOLocalMove(new Vector3(579.7f, 1472.3f), .5f);
        //Tween moneyScaleTween = moneyImageGO.transform.DOScale(Vector3.one * 1.39f, .1f);
        //Tween moneyPunchScaleTween = moneyImageGO.transform.DOPunchScale(Vector3.one * .5f, .1f);

        //sequence.Insert(0f, moveUpTween).Insert(.25f, moveToMoneyBGTween).Insert(.65f, moneyScaleTween).Insert(.7f, moneyPunchScaleTween)
        //    .OnStart(() => moneyImageGO.SetActive(true))
        //    .OnComplete(() =>
        //    {
        //        GameManager.Instance.UpdateMoney(income);
        //        ObjectPooler.Instance.PushToQueue("moneyImage", moneyImageGO, false);
        //        moneyImageGO.transform.localScale = Vector3.one;
        //    });
        GameManager.Instance.UpdateMoney(income);
    }

    Sequence enemyWallHealthSequence;
    void OnEnemyWallHealthChanged(int amount)
    {
        if (enemyWallHealthSequence != null && enemyWallHealthSequence.IsActive())
        {
            enemyWallHealthSequence.Kill();
        }

        enemyWallHealthSequence = DOTween.Sequence();

        enemyWallHealthBarFiller.fillAmount = GameManager.Instance.enemyWallHealthNormalized;

        Tween enemyWallHealthBarFillerWhiteTween = DOVirtual.Float(enemyWallHealthBarFillerWhite.fillAmount, GameManager.Instance.enemyWallHealthNormalized, .2f, floatValue =>
        {
            enemyWallHealthBarFillerWhite.fillAmount = floatValue;
        }).SetEase(Ease.OutQuad);

        enemyWallHealthSequence.Insert(.0f, enemyWallHealthBarFillerWhiteTween)
            .SetDelay(.75f)
            .OnComplete(() => enemyWallHealthSequence = null);
    }

    Sequence playerWallHealthSequence;
    void OnPlayerWallHealthChanged(int amount)
    {
        if (playerWallHealthSequence != null && playerWallHealthSequence.IsActive())
        {
            playerWallHealthSequence.Kill();
        }

        playerWallHealthSequence = DOTween.Sequence();

        playerWallHealthBarFiller.fillAmount = GameManager.Instance.playerWallHealthNormalized;

        Tween playerWallHealthBarFillerWhiteTween = DOVirtual.Float(playerWallHealthBarFillerWhite.fillAmount, GameManager.Instance.playerWallHealthNormalized, .2f, floatValue =>
        {
            playerWallHealthBarFillerWhite.fillAmount = floatValue;
        }).SetEase(Ease.OutQuad);

        playerWallHealthSequence.Insert(.0f, playerWallHealthBarFillerWhiteTween)
            .SetDelay(.75f)
            .OnComplete(() => playerWallHealthSequence = null);
    }

    Tween tapToStartTween;
    void Start()
    {
        System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-US");
        //StartCoroutine(BoostsAnimationCoroutine(/*buraya boostlar gelecek*/));

        tapToStartImage.transform.DORewind();
        tapToStartTween = tapToStartImage.transform.DOPunchScale(Vector3.one * .2f, 2f, elasticity: 0, vibrato: 1)
            .SetEase(Ease.Linear)
            .SetLoops(-1);
    }

    void Update()
    {
        if (targetIndicators.Count > 0)
        {
            targetIndicators.ForEach(targetIndicator => targetIndicator.UpdateTargetIndicator());
        }
    }

    private void OnGameStarted()
    {
        //ElephantSDK.Elephant.LevelStarted(currentLevel);

        //startScreen_LevelText.text = "Level " + GameManager.Instance.level.ToString();
        //startScreen_CollectibleText.text = Mathf.RoundToInt(GameManager.Instance.currentMoney).ToString();
        startScreen_CollectibleText.text = Mathf.RoundToInt(GameManager.Instance.currentMoney).ToString();
        startScreen_LevelText.text = "Level " + GameManager.Instance.level.ToString();

        HandleIncrementals();
    }

    private void HandleIncrementals()
    {
        int currentMoney = GameManager.Instance.currentMoney;
        Settings settings = GameManager.Instance.settings;

        // income
        int incomeLevel = GameManager.Instance.incomeLevel;
        int incomeUpgradePrice = settings.GetIncomeUpgradePrice(incomeLevel);

        if (incomeUpgradePrice <= currentMoney)
        {
            incomeIncrementDisable.SetActive(false);
            incomeIncrementEnable.SetActive(true);

            incomeIncrementEnable_LevelText.text = "LVL " + (incomeLevel);
            incomeIncrementEnable_MoneyText.text = incomeUpgradePrice.ToString();
        }
        else
        {
            incomeIncrementEnable.SetActive(false);
            incomeIncrementDisable.SetActive(true);

            incomeIncrementDisable_LevelText.text = "LVL " + (incomeLevel);
            incomeIncrementDisable_MoneyText.text = incomeUpgradePrice.ToString();
        }

        // Wall Health
        int wallLevel = GameManager.Instance.wallLevel;
        int wallUpgradePrice = settings.GetWallUpgradePrice(wallLevel);

        if (wallUpgradePrice <= currentMoney)
        {
            wallHealthIncrementDisable.SetActive(false);
            wallHealthIncrementEnable.SetActive(true);

            wallHealthIncrementEnable_LevelText.text = "LVL " + (wallLevel);
            wallHealthIncrementEnable_MoneyText.text = wallUpgradePrice.ToString();
        }
        else
        {
            wallHealthIncrementEnable.SetActive(false);
            wallHealthIncrementDisable.SetActive(true);

            wallHealthIncrementDisable_LevelText.text = "LVL " + (wallLevel);
            wallHealthIncrementDisable_MoneyText.text = wallUpgradePrice.ToString();
        }

        // Spawn
        int spawnLevel = GameManager.Instance.spawnLevelLevel;
        int spawnUpgradePrice = settings.GetSpawnUpgradePrice(spawnLevel);

        if (spawnUpgradePrice <= currentMoney)
        {
            spawnLevelIncrementDisable.SetActive(false);
            spawnLevelIncrementEnable.SetActive(true);

            spawnLevelIncrementEnable_LevelText.text = "LVL " + (spawnLevel);
            spawnLevelIncrementEnable_MoneyText.text = spawnUpgradePrice.ToString();
        }
        else
        {
            spawnLevelIncrementEnable.SetActive(false);
            spawnLevelIncrementDisable.SetActive(true);

            spawnLevelIncrementDisable_LevelText.text = "LVL " + (spawnLevel);
            spawnLevelIncrementDisable_MoneyText.text = spawnUpgradePrice.ToString();
        }
    }

    public void IncomeIncrementalButtonClick()
    {
        int currentMoney = GameManager.Instance.currentMoney;
        Settings settings = GameManager.Instance.settings;

        // income
        int incomeLevel = GameManager.Instance.incomeLevel;
        int incomeUpgradePrice = settings.GetIncomeUpgradePrice(incomeLevel);
        int nextUpgradePrice = settings.GetIncomeUpgradePrice(incomeLevel + 1);

        CheckSpawnLevelIncremental(currentMoney - incomeUpgradePrice);
        CheckWallHealthIncremental(currentMoney - incomeUpgradePrice);

        if (currentMoney - incomeUpgradePrice >= nextUpgradePrice)
        {
            incomeIncrementDisable.SetActive(false);
            incomeIncrementEnable.SetActive(true);

            incomeIncrementEnable_LevelText.text = "LVL " + (incomeLevel + 1);
            incomeIncrementEnable_MoneyText.text = nextUpgradePrice.ToString();
        }
        else
        {
            incomeIncrementEnable.SetActive(false);
            incomeIncrementDisable.SetActive(true);

            incomeIncrementDisable_LevelText.text = "LVL " + (incomeLevel + 1);
            incomeIncrementDisable_MoneyText.text = nextUpgradePrice.ToString();
        }

        GameManager.Instance.UpdateMoney(-incomeUpgradePrice);
        GameManager.Instance.UpgradeIncomeLevel();
    }

    public void WallHealthIncrementalButtonClick()
    {
        int currentMoney = GameManager.Instance.currentMoney;
        Settings settings = GameManager.Instance.settings;

        // income
        int wallLevel = GameManager.Instance.wallLevel;
        int wallHealthUpgradePrice = settings.GetWallUpgradePrice(wallLevel);
        int nextUpgradePrice = settings.GetWallUpgradePrice(wallLevel + 1);

        CheckIncomeIncremental(currentMoney - wallHealthUpgradePrice);
        CheckSpawnLevelIncremental(currentMoney - wallHealthUpgradePrice);

        if (currentMoney - wallHealthUpgradePrice >= nextUpgradePrice)
        {
            wallHealthIncrementDisable.SetActive(false);
            wallHealthIncrementEnable.SetActive(true);

            wallHealthIncrementEnable_LevelText.text = "LVL " + (wallLevel + 1);
            wallHealthIncrementEnable_MoneyText.text = nextUpgradePrice.ToString();
        }
        else
        {
            wallHealthIncrementEnable.SetActive(false);
            wallHealthIncrementDisable.SetActive(true);

            wallHealthIncrementDisable_LevelText.text = "LVL " + (wallLevel + 1);
            wallHealthIncrementDisable_MoneyText.text = nextUpgradePrice.ToString();
        }

        GameManager.Instance.UpdateMoney(-wallHealthUpgradePrice);
        GameManager.Instance.UpgradeWallHealthLevel();
    }

    public void SpawnLevelIncrementalButtonClick()
    {
        int currentMoney = GameManager.Instance.currentMoney;
        Settings settings = GameManager.Instance.settings;

        // income
        int spawnLevelLevel = GameManager.Instance.spawnLevelLevel;
        int spawnLevelUpgradePrice = settings.GetSpawnUpgradePrice(spawnLevelLevel);
        int nextUpgradePrice = settings.GetSpawnUpgradePrice(spawnLevelLevel + 1);

        CheckIncomeIncremental(currentMoney - spawnLevelUpgradePrice);
        CheckWallHealthIncremental(currentMoney - spawnLevelUpgradePrice);

        if (currentMoney - spawnLevelUpgradePrice >= nextUpgradePrice)
        {
            spawnLevelIncrementDisable.SetActive(false);
            spawnLevelIncrementEnable.SetActive(true);

            spawnLevelIncrementEnable_LevelText.text = "LVL " + (spawnLevelLevel + 1);
            spawnLevelIncrementEnable_MoneyText.text = nextUpgradePrice.ToString();
        }
        else
        {
            spawnLevelIncrementEnable.SetActive(false);
            spawnLevelIncrementDisable.SetActive(true);

            spawnLevelIncrementDisable_LevelText.text = "LVL " + (spawnLevelLevel + 1);
            spawnLevelIncrementDisable_MoneyText.text = nextUpgradePrice.ToString();
        }

        GameManager.Instance.UpdateMoney(-spawnLevelUpgradePrice);
        GameManager.Instance.UpgradeSpawnLevel();
    }

    void CheckWallHealthIncremental(int moneyToCheckFor)
    {
        Settings settings = GameManager.Instance.settings;
        int wallLevel = GameManager.Instance.wallLevel;
        int wallUpgradePrice = settings.GetWallUpgradePrice(wallLevel);

        if (moneyToCheckFor >= wallUpgradePrice)
        {
            wallHealthIncrementDisable.SetActive(false);
            wallHealthIncrementEnable.SetActive(true);

            wallHealthIncrementEnable_LevelText.text = "LVL " + (wallLevel);
            wallHealthIncrementEnable_MoneyText.text = wallUpgradePrice.ToString();
        }
        else
        {
            wallHealthIncrementEnable.SetActive(false);
            wallHealthIncrementDisable.SetActive(true);

            wallHealthIncrementDisable_LevelText.text = "LVL " + (wallLevel);
            wallHealthIncrementDisable_MoneyText.text = wallUpgradePrice.ToString();
        }
    }

    void CheckIncomeIncremental(int moneyToCheckFor)
    {
        Settings settings = GameManager.Instance.settings;
        int incomeLevel = GameManager.Instance.incomeLevel;
        int incomeUpgradePrice = settings.GetIncomeUpgradePrice(incomeLevel);

        if (moneyToCheckFor >= incomeUpgradePrice)
        {
            incomeIncrementDisable.SetActive(false);
            incomeIncrementEnable.SetActive(true);

            incomeIncrementEnable_LevelText.text = "LVL " + (incomeLevel);
            incomeIncrementEnable_MoneyText.text = incomeUpgradePrice.ToString();
        }
        else
        {
            incomeIncrementEnable.SetActive(false);
            incomeIncrementDisable.SetActive(true);

            incomeIncrementDisable_LevelText.text = "LVL " + (incomeLevel);
            incomeIncrementDisable_MoneyText.text = incomeUpgradePrice.ToString();
        }
    }

    void CheckSpawnLevelIncremental(int moneyToCheckFor)
    {
        Settings settings = GameManager.Instance.settings;
        int spawnLevel = GameManager.Instance.spawnLevelLevel;
        int spawnLevelUpgradePrice = settings.GetSpawnUpgradePrice(spawnLevel);

        if (moneyToCheckFor >= spawnLevelUpgradePrice)
        {
            spawnLevelIncrementDisable.SetActive(false);
            spawnLevelIncrementEnable.SetActive(true);

            spawnLevelIncrementEnable_LevelText.text = "LVL " + (spawnLevel);
            spawnLevelIncrementEnable_MoneyText.text = spawnLevelUpgradePrice.ToString();
        }
        else
        {
            spawnLevelIncrementEnable.SetActive(false);
            spawnLevelIncrementDisable.SetActive(true);

            spawnLevelIncrementDisable_LevelText.text = "LVL " + (spawnLevel);
            spawnLevelIncrementDisable_MoneyText.text = spawnLevelUpgradePrice.ToString();
        }
    }

    private void OnLevelStarted()
    {
        inGameScreen_CollectibleText.text = Mathf.RoundToInt(GameManager.Instance.currentMoney).ToString();
        inGameScreen_LevelText.text = "Level " + GameManager.Instance.level.ToString();

        startScreen.gameObject.SetActive(false);
        inGameScreen.gameObject.SetActive(true);

        StartCoroutine(HandleBuyButton());
    }

    IEnumerator HandleBuyButton()
    {
        buyButton.interactable = GameManager.Instance.buyPrice <= GameManager.Instance.currentMoney && BenchManager.Instance.availableBenches.Exists(bench => bench.isEmpty);
        yield return Utils.GetWaitForSeconds(1f);
        buyButton.interactable = GameManager.Instance.buyPrice <= GameManager.Instance.currentMoney && BenchManager.Instance.availableBenches.Exists(bench => bench.isEmpty);
    }

    void OnLevelAccomplished()
    {
        winScreen_CollectibleText.text = Mathf.RoundToInt(GameManager.Instance.currentMoney).ToString();
        winScreen_LevelEndMoneyText.text = GameManager.Instance.moneyEarnedInLevel + " x " + GameManager.Instance.multiplier;
        winScreenLight.DORotate(new Vector3(0, 0, 360), 10f, RotateMode.FastBeyond360)
            .SetLoops(-1)
            .SetEase(Ease.Linear);

        inGameScreen.gameObject.SetActive(false);
        winScreen.gameObject.SetActive(true);

        Sequence sequence = DOTween.Sequence();

        float timePos = 0f;
        for (int i = 0; i < 7; i++)
        {
            Image moneyImage = ObjectPooler.Instance
                .SpawnFromPool("moneyImage", winScreen_LevelEndMoneyImage.transform.position, Quaternion.identity, false).GetComponent<Image>();
            moneyImage.transform.localScale = winScreen_LevelEndMoneyImage.transform.localScale;

            Tween moneySpreadTween = moneyImage.transform.DOMove(moneyImageAnimRefs[i].position, .35f)
                .OnStart(() => moneyImage.gameObject.SetActive(true));

            Tween moneyMoveTween = moneyImage.transform.DOMove(winScreen_moneyImageRef.position, .5f)
                .OnComplete(() =>
                {
                    ObjectPooler.Instance.PushToQueue("moneyImage", moneyImage.gameObject);
                });

            sequence.Insert(0f, moneySpreadTween).Insert(timePos + .75f, moneyMoveTween);
            timePos += .05f;
        }

        sequence.SetDelay(1f)
            .OnComplete(() =>
            {
                GameManager.Instance.UpdateMoney(GameManager.Instance.moneyEarnedInLevel * GameManager.Instance.multiplier);
                StartCoroutine(ShowNextButton());
            });
    }

    IEnumerator ShowNextButton()
    {
        yield return Utils.GetWaitForSeconds(1f);
        nextButton.gameObject.SetActive(true);
    }

    void OnLevelFailed()
    {
        loseScreenLight.DORotate(new Vector3(0, 0, 360), 10f, RotateMode.FastBeyond360)
            .SetLoops(-1)
            .SetEase(Ease.Linear);

        inGameScreen.gameObject.SetActive(false);
        loseScreen.gameObject.SetActive(true);
    }

    Tween moneyDecreaseTween;
    void OnMoneyUpdated(int updatedAmount)
    {
        // posx: 783.9 posy: 1593.3
        // posx: 783.9 posy: 1530.601

        if (updatedAmount > 0)
        {
            GameObject moneyTextGO = ObjectPooler.Instance.SpawnFromPool("moneyText", Vector3.zero, Quaternion.identity, false);
            moneyTextGO.transform.localScale = Vector3.one;

            TextMeshProUGUI moneyTextMesh = moneyTextGO.GetComponent<TextMeshProUGUI>();
            moneyTextMesh.text = "+" + updatedAmount;

            RectTransform rectTransform = moneyTextGO.GetComponent<RectTransform>();
            rectTransform.anchoredPosition = new Vector2(783.9f, 1530.601f);
            rectTransform.DOAnchorPosY(1593.3f, .25f)
                .OnStart(() => 
                {
                    moneyTextGO.SetActive(true);
                    inGameScreen_CollectibleText.text = Mathf.RoundToInt(GameManager.Instance.currentMoney).ToString();
                    winScreen_CollectibleText.text = Mathf.RoundToInt(GameManager.Instance.currentMoney).ToString();
                })
                .OnComplete(() =>
                {
                    ObjectPooler.Instance.PushToQueue("moneyText", moneyTextGO, false);
                });

            buyButton.interactable = GameManager.Instance.buyPrice <= GameManager.Instance.currentMoney && BenchManager.Instance.availableBenches.Exists(bench => bench.isEmpty);
        }
        else
        {
            if (moneyDecreaseTween != null && moneyDecreaseTween.IsActive())
            {
                moneyDecreaseTween.Kill();
            }

            moneyDecreaseTween = DOVirtual.Int(int.Parse(inGameScreen_CollectibleText.text), GameManager.Instance.currentMoney, .5f, intValue =>
            {
                inGameScreen_CollectibleText.text = intValue.ToString();
                startScreen_CollectibleText.text = intValue.ToString();
            }).OnComplete(() => 
            {
                moneyDecreaseTween = null;
                buyButton.interactable = GameManager.Instance.buyPrice <= GameManager.Instance.currentMoney && BenchManager.Instance.availableBenches.Exists(bench => bench.isEmpty);
            });

            //inGameScreen_CollectibleText.text = Mathf.RoundToInt(GameManager.Instance.currentMoney).ToString();
            //startScreen_CollectibleText.text = Mathf.RoundToInt(GameManager.Instance.currentMoney).ToString();
        }
    }

    public TargetIndicator AddTargetIndicator(GameObject target, Color color, Sprite inScreenImage, Sprite offScreenImage)
    {
        Canvas canvas = GetComponent<Canvas>();
        //TargetIndicator indicator = Instantiate(targetIndicatorPrefab, canvas.transform);
        TargetIndicator indicator = ObjectPooler.Instance.SpawnFromPool("targetIndicator", transform.position, Quaternion.identity, false).GetComponent<TargetIndicator>();
        indicator.InitialiseTargetIndicator(target, CameraController.Instance.cam, canvas);
        indicator.SetImageAndColors(color, inScreenImage, offScreenImage);
        indicator.transform.SetParent(targetIndicatorsParent, false);
        indicator.rectTransform.localScale = Vector3.one * .45f;
        targetIndicators.Add(indicator);

        indicator.gameObject.SetActive(true);

        return indicator;
    }

    public void ChangeIndicatorTarget(TargetIndicator indicator, GameObject target)
    {
        indicator.InitialiseTargetIndicator(target, CameraController.Instance.cam, GetComponent<Canvas>());
    }

    public void RemoveTargetIndicator(TargetIndicator indicator)
    {
        indicator.gameObject.SetActive(false);
        targetIndicators.Remove(indicator);

        ObjectPooler.Instance.PushToQueue("targetIndicator", indicator.gameObject, false);
    }

    IEnumerator BoostsAnimationCoroutine(params Transform[] boosts)
    {
        yield return new WaitForSeconds(2.0f);

        Sequence sequence = DOTween.Sequence();

        Ease ease = Ease.InOutBounce;
        Vector3 punchScale = Vector3.one * .1f;
        float duration = .5f;
        int vibrato = 1;


        foreach (Transform boost in boosts)
        {
            sequence.Join(boost.DOPunchScale(punchScale, duration, vibrato).SetEase(ease));
        }

        sequence.SetLoops(-1, LoopType.Yoyo);
        sequence.SetDelay(1.5f);
    }

    IEnumerator UpdateMoneyDelayed(int counter, float delay)
    {
        yield return new WaitForSeconds(1.5f);

        for (int i = 0; i < counter; i++)
        {
            GameManager.Instance.UpdateMoney(1);
            yield return new WaitForSeconds(delay);
        }
    }

    IEnumerator PushTheParticleToQueueAfterPlay(ParticleSystem particle, string particleObjectPoolTag)
    {
        particle.Play();
        yield return Utils.GetWaitForSeconds(particle.main.duration);
        ObjectPooler.Instance.PushToQueue(particleObjectPoolTag, particle.gameObject);
    }

    #region Button Clicks

    public void BuyButtonClick()
    {
        Taptic.Light();
        int currentMoney = GameManager.Instance.currentMoney;
        int buyPrice = GameManager.Instance.buyPrice;

        buyButton.interactable = buyPrice <= (currentMoney - buyPrice) && BenchManager.Instance.availableBenches.Exists(bench => bench.isEmpty);

        if (BenchManager.Instance.availableBenches.Exists(bench => bench.isEmpty))
        {
            BenchPlatform availableBench = BenchManager.Instance.availableBenches.Find(bench => bench.isEmpty);
            if (availableBench != null)
            {
                Snapper benchSnapper = availableBench.self.GetComponent<Snapper>();
                GameObject stickmanGO = ObjectPooler.Instance.SpawnFromPool("stickman", benchSnapper.snapPoint, Quaternion.identity, false);
                availableBench.Set(stickmanGO.transform);
                StickmanController stickman = stickmanGO.GetComponent<StickmanController>();

                int randomMatId = UnityEngine.Random.Range(0, MaterialProvider.Instance.inGameMaterials.Count);

                if (SpawnManager.Instance.firstEnemy)
                {
                    randomMatId = SpawnManager.Instance.firstEnemy.currentLane.inGameMaterialId;
                }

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

        GameManager.Instance.UpdateMoney(-buyPrice);
    }

    public void TapToStartButtonClick()
    {
        Taptic.Light();

        startScreen.gameObject.SetActive(false);
        inGameScreen.gameObject.SetActive(true);

        GameManager.Instance.StartLevel();

        tapToStartTween.Kill();
    }

    public void RetryButtonClick()
    {
        Taptic.Light();
        retryButton.interactable = false;
        GameManager.Instance.RestartLevel();
    }

    public void NextLevelButtonClick()
    {
        Taptic.Light();

        GameManager.Instance.NextLevel();
    }

    #endregion
}
