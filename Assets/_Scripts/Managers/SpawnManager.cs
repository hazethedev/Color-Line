using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class SpawnManager : Singleton<SpawnManager>
{
    public int minSpawnLevel;
    public int maxSpawnLevel;

    float spawnCooldown = 15f;
    float spawnElapsedTime;
    float defenceSpawnCooldown = 5f;
    float defenceSpawnElapsedTime;
    bool canDefence = false;

    float elapsedTimeForFirstEnemy = 14f;
    bool firstEnemySend = false;
    public StickmanController firstEnemy;
    [SerializeField] private InGameEventChannel inGameEventChannel;

    protected override void Awake()
    {
        base.Awake();

        inGameEventChannel.SnappedOnLaneEvent += OnSnappedOnLane;
    }

    void OnDestroy()
    {
        inGameEventChannel.SnappedOnLaneEvent -= OnSnappedOnLane;
    }

    void Start()
    {
        minSpawnLevel = 1;
        maxSpawnLevel = GameManager.Instance.spawnLevel + 2;
        spawnElapsedTime = elapsedTimeForFirstEnemy;
    }

    void Update()
    {
        Utils.WithCooldown(spawnCooldown, ref spawnElapsedTime, HandleSpawn);
    }

    void HandleSpawn()
    {
        LaneController lane = LaneManager.Instance.lanes[Random.Range(0, LaneManager.Instance.lanes.Count)];

        Vector3 spawnPos = lane.EnemySnapPoint.position;
        spawnPos.z += 2f;
        StickmanController enemy = ObjectPooler.Instance.SpawnFromPool("stickman", spawnPos, Quaternion.identity, false)
            .GetComponent<StickmanController>();

        enemy.AsEnemy(Random.Range(minSpawnLevel, maxSpawnLevel));

        int randomMatIndex = Random.Range(0, MaterialProvider.Instance.inGameMaterials.Count);
        enemy.SetMaterial(randomMatIndex);

        enemy.gameObject.SetActive(true);
        enemy.SetLane(lane);

        if (!firstEnemySend)
        {
            enemy.isFirstEnemy = true;
            firstEnemy = enemy;
        }

        Vector3 jumpPos = lane.EnemySnapPoint.position;
        jumpPos.z -= 2f;
        enemy.transform.DOJump(jumpPos, 3f, 1, .5f)
            .OnStart(() => enemy.Jump())
            .OnComplete(() =>
            {
                lane.AddRunner(enemy, true);
            });
    }

    void OnSnappedOnLane(StickmanController stickman, LaneController lane)
    {
        if (firstEnemy != null && !firstEnemySend)
        {
            firstEnemySend = true;
            firstEnemy.Run();
            firstEnemy = null;
            enabled = true;
        }

        StickmanController enemy = ObjectPooler.Instance.SpawnFromPool("stickman", lane.EnemySnapPoint.position, Quaternion.identity, false)
            .GetComponent<StickmanController>();

        enemy.AsEnemy(Random.Range(minSpawnLevel, maxSpawnLevel));

        int randomMatIndex = Random.Range(0, MaterialProvider.Instance.inGameMaterials.Count);
        enemy.SetMaterial(randomMatIndex);

        enemy.gameObject.SetActive(true);
        enemy.SetLane(lane);

        Vector3 jumpPos = lane.EnemySnapPoint.position;
        jumpPos.z -= 2f;
        enemy.transform.DOJump(jumpPos, 3f, 1, .5f)
            .OnStart(() => enemy.Jump())
            .OnComplete(() =>
            {
                lane.AddRunner(enemy, true);
            });
    }
}
