using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "GameSettings")]
public class Settings : ScriptableObject
{
    [Header("Init values")]
    public int income;
    public int incomeUpgradePrice;
    public int wallHealth;
    public int wallUpgradePrice;
    public int spawnLevel = 1;
    public int spawnLevelUpgradePrice;
    public int benchSlotUnlockPrice;

    [Header("Behaviours")]
    public List<IncomeBehaviour> incomeBehaviours;
    public List<SpawnBehaviour> spawnBehaviours;
    public List<WallBehaviour> wallBehaviours;
    public List<InGameLevelBehaviour> inGameLevelBehaviours;

    public int GetWallHealth(int wallLevel)
    {
        return wallHealth + (wallHealth * (wallLevel - 1));
        //return wallBehaviours.Find(wallBehaviour => wallBehaviour.level == wallLevel).wallHealth;
    }

    public int GetWallUpgradePrice(int wallLevel)
    {
        return wallUpgradePrice * Mathf.RoundToInt(Mathf.Pow(2, wallLevel - 1));
        //return wallBehaviours.Find(wallBehaviour => wallBehaviour.level == wallLevel).upgradePrice;
    }

    public int GetSpawnLevel(int spawnLevel)
    {
        return spawnLevel;
        //return spawnBehaviours.Find(spawnBehaviour => spawnBehaviour.level == spawnLevel).spawnLevel;
    }

    public int GetSpawnUpgradePrice(int spawnLevel)
    {
        return spawnLevelUpgradePrice * Mathf.RoundToInt(Mathf.Pow(2, spawnLevel - 1));
        //return spawnBehaviours.Find(spawnBehaviour => spawnBehaviour.level == spawnLevel).upgradePrice;
    }

    public int GetIncome(int incomeLevel)
    {
        return incomeLevel;
        //return incomeBehaviours.Find(incomeBehaviour => incomeBehaviour.level == incomeLevel).incomePerPunch;
    }

    public int GetIncomeUpgradePrice(int incomeLevel)
    {
        return incomeUpgradePrice * Mathf.RoundToInt(Mathf.Pow(2, incomeLevel - 1)); 
        //return incomeBehaviours.Find(incomeBehaviour => incomeBehaviour.level == incomeLevel).upgradePrice;
    }

    public int GetEnemyWallHealth(int inGameLevel)
    {
        //return inGameLevelBehaviours.Find(inGameLevelBehaviour => inGameLevelBehaviour.level == inGameLevel).enemyWallHealth;
        int addition = inGameLevel % 2 == 0 ? 0 : ((int)(wallHealth * .5f)) * ((int)((inGameLevel - 1) * .5f));
        return wallHealth + addition;
    }

    public int GetLaneCount(int inGameLevel)
    {
        return inGameLevelBehaviours.Find(inGameLevelBehaviour => inGameLevelBehaviour.level == inGameLevel).laneCount;
    }

    public int GetBenchSlotUnlockPrice()
    {
        return benchSlotUnlockPrice;
    }
}

[System.Serializable]
public class IncomeBehaviour
{
    public int level;
    public int incomePerPunch;
    public int upgradePrice;
}

[System.Serializable]
public class SpawnBehaviour
{
    public int level;
    public int spawnLevel;
    public int upgradePrice;
}

[System.Serializable]
public class WallBehaviour
{
    public int level;
    public int wallHealth;
    public int upgradePrice;
}

[System.Serializable]
public class InGameLevelBehaviour
{
    public int level;
    public int enemyWallHealth;
    public int laneCount;
}
