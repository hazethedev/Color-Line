using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;

[DefaultExecutionOrder(-5)]
public class GameManager : Singleton<GameManager>
{
    public Transform platform;
    public int level { get; private set; } = 1;
    public bool started { get; private set; }
    public bool ended { get; private set; }
    public bool paused { get; private set; }
    public int currentMoney { get; private set; } = 0;
    public int moneyEarnedInLevel = 0;
    public int multiplier = 1;

    public Settings settings;

    // wall state
    public int playerMaxWallHealth;
    public int playerWallHealth;
    public int enemyMaxWallHealth;
    public int enemyWallHealth;
    public Transform playerWallJumpPointRef;
    public Transform enemyWallJumpPointRef;

    public int wallLevel { get; private set; }

    public int spawnLevelLevel { get; private set; }
    public int spawnLevel { get; private set; }
    public int incomeLevel { get; private set; }
    public int incomePerPunch { get; private set; }
    //public int benchCount { get; private set; }

    public int buyPrice => 3 * Mathf.RoundToInt(Mathf.Pow(2, spawnLevelLevel - 1));

    public float playerWallHealthNormalized => playerWallHealth / (float)playerMaxWallHealth;
    public float enemyWallHealthNormalized => enemyWallHealth / (float)enemyMaxWallHealth;

    [SerializeField] private InGameEventChannel _inGameEventChannel;
    public InGameEventChannel inGameEventChannel => _inGameEventChannel;

    void Start()
    {
        Input.multiTouchEnabled = false;
        HandleData();
        _inGameEventChannel.RaiseGameStartedEvent();
        //StartLevel();
    }

    void HandleData()
    {
        level = JSONDataManager.Instance.data.inGameLevel;
        currentMoney = JSONDataManager.Instance.data.totalMoney;
        wallLevel = JSONDataManager.Instance.data.wallLevel;
        playerWallHealth = settings.GetWallHealth(wallLevel);
        playerMaxWallHealth = playerWallHealth;
        enemyWallHealth = settings.GetEnemyWallHealth(JSONDataManager.Instance.data.inGameLevel);
        enemyMaxWallHealth = enemyWallHealth;
        spawnLevelLevel = JSONDataManager.Instance.data.spawnLevel;
        spawnLevel = settings.GetSpawnLevel(spawnLevelLevel);
        incomeLevel = JSONDataManager.Instance.data.incomeLevel;
        incomePerPunch = settings.GetIncome(incomeLevel);
        //benchCount = JSONDataManager.Instance.data.benchCount;
    }

    public void StartLevel()
    {
        started = true;
        //ElephantSDK.Elephant.LevelStarted(JSONDataManager.Instance.data.inGameLevel);
        BenchManager.Instance.enabled = true;
        SpawnManager.Instance.enabled = true;
        _inGameEventChannel.RaiseLevelStartedEvent();
    }

    public void NextLevel()
    {
        DOTween.KillAll();

        JSONDataManager.Instance.data.inGameLevel++;
        JSONDataManager.Instance.SaveData();

        if (JSONDataManager.Instance.data.inGameLevel >= 5)
        {
            SceneManager.LoadScene(5);
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }

    public void EndLevel(bool success = true)
    {
        SpawnManager.Instance.enabled = false;

        foreach (StickmanController stickman in FindObjectsOfType<StickmanController>())
        {
            if (stickman.isEnemy && stickman.state == StickmanState.Run)
            {
                stickman.RemoveUI();
                stickman.gameObject.SetActive(false);
            }

            stickman.isDraggable = false;
            stickman.enabled = false;
        }

        if (success)
        {
            _inGameEventChannel.RaiseLevelAccomplishedEvent();
        }
        else
        {
            _inGameEventChannel.RaiseLevelFailedEvent();
        }

        ended = true;
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Pause()
    {
        paused = true;
    }

    public void Resume()
    {
        paused = false;
    }

    public void UpdateMoney(int amount)
    {
        currentMoney += amount;
        JSONDataManager.Instance.data.totalMoney = currentMoney;
        JSONDataManager.Instance.SaveData();

        if (amount > 0)
        {
            moneyEarnedInLevel += amount;
        }

        _inGameEventChannel.RaiseMoneyUpdatedEvent(amount);
    }

    public bool TryUpdateMoney(int amount)
    {

        if (currentMoney < amount)
        {
            return false;
        }
        else
        {
            currentMoney += amount;

            _inGameEventChannel.RaiseMoneyUpdatedEvent(amount);

            return true;
        }
    }

    void OnDisable()
    {
        JSONDataManager.Instance.SaveData();
    }

    public void OnPlayerWallTriggerEnter(StickmanController stickman)
    {
        if (!stickman.isEnemy)
            return;

        stickman.RemoveUI();
        stickman.enabled = false;
        Vector3 jumpPos = stickman.transform.position;
        jumpPos.z = playerWallJumpPointRef.position.z;
        jumpPos.y = playerWallJumpPointRef.position.y;
        stickman.transform.DOJump(jumpPos, .1f, 1, .5f)
            .SetDelay(.5f)
            .OnStart(() =>
            {
                stickman.JumpAttack();
            })
            .OnComplete(() =>
            {
                StartCoroutine(PushParticleToQueueAfterPlay(jumpPos));

                ObjectPooler.Instance.PushToQueue("stickman", stickman.gameObject);
                stickman.currentLane.RemoveRunner(stickman, true);

                int hitPower = CalculateHitPower(stickman);

                if (playerWallHealth - hitPower <= 0)
                {
                    EndLevel(false);
                }
                else
                {
                    playerWallHealth -= hitPower;
                    //inGameEventChannel.RaisePlayerWallHealthChangedEvent(stickman.level);
                }

                inGameEventChannel.RaisePlayerWallHealthChangedEvent(stickman.level);

                stickman.ResetAll();
            });
    }

    IEnumerator PushParticleToQueueAfterPlay(Vector3 position)
    {
        GameObject particleGO = ObjectPooler.Instance
            .SpawnFromPool("expParticle", Vector3.zero, Quaternion.Euler(new Vector3(-90f, 0f, 0f)), false);
        ParticleSystem particle = particleGO.GetComponent<ParticleSystem>();
        particle.transform.position = position;
        particleGO.SetActive(true);
        particle.Play();

        yield return Utils.GetWaitForSeconds(1f);

        ObjectPooler.Instance.PushToQueue("expParticle", particleGO);
    }

    public void OnEnemyWallTriggerEnter(StickmanController stickman)
    {
        if (stickman.isEnemy)
            return;

        stickman.RemoveUI();
        Vector3 jumpPos = stickman.transform.position;
        jumpPos.z = enemyWallJumpPointRef.position.z;
        jumpPos.y = enemyWallJumpPointRef.position.y;
        stickman.transform.DOJump(jumpPos, .1f, 1, .5f)
            .SetDelay(.5f)
            .OnStart(() =>
            {
                stickman.JumpAttack();
            })
            .OnComplete(() =>
            {
                StartCoroutine(PushParticleToQueueAfterPlay(jumpPos));

                ObjectPooler.Instance.PushToQueue("stickman", stickman.gameObject);
                stickman.currentLane.RemoveRunner(stickman, false);

                int hitPower = CalculateHitPower(stickman);

                if (enemyWallHealth - hitPower <= 0)
                {
                    EndLevel();
                }
                else
                {
                    enemyWallHealth -= hitPower;
                    //inGameEventChannel.RaiseEnemyWallHealthChangedEvent(stickman.level);
                }

                inGameEventChannel.RaiseEnemyWallHealthChangedEvent(stickman.level);

                stickman.ResetAll();
            });
    }

    public bool CanEvolve(StickmanController s1, StickmanController s2)
    {
        return s1.inGameMaterialId == s2.inGameMaterialId;
    }

    public void RemoveStickman(StickmanController stickman)
    {
        ObjectPooler.Instance.PushToQueue("stickman", stickman.gameObject);
        stickman.RemoveUI();
        stickman.ResetAll();

        int index = BenchManager.Instance.GetIndexFromRetained(stickman.transform);
        if (index != -1)
        {
            BenchManager.Instance.availableBenches.Find(bench => bench.index == index).Pop();
        }
    }

    public void OnEnemyLevelDecrease(StickmanController ally, StickmanController enemy)
    {
        inGameEventChannel.RaiseEnemyLevelDecreasedEvent(ally, enemy);
    }

    // Incremental Handling
    public void UpgradeIncomeLevel()
    {
        incomeLevel++;
        incomePerPunch = settings.GetIncome(incomeLevel);
        JSONDataManager.Instance.data.incomeLevel = incomeLevel;
        JSONDataManager.Instance.SaveData();
    }

    public void UpgradeWallHealthLevel()
    {
        wallLevel++;
        playerWallHealth = settings.GetWallHealth(wallLevel);
        JSONDataManager.Instance.data.wallLevel = wallLevel;
        JSONDataManager.Instance.SaveData();
    }

    public void UpgradeSpawnLevel()
    {
        spawnLevelLevel++;
        spawnLevel = settings.GetSpawnLevel(spawnLevelLevel);
        JSONDataManager.Instance.data.spawnLevel = spawnLevelLevel;
        JSONDataManager.Instance.SaveData();
    }

    int CalculateHitPower(StickmanController stickman)
    {
        return stickman.level * 2;
    }
}
