using System.Collections;
using System.Collections.Generic;

using System.IO;

using UnityEngine;

[DefaultExecutionOrder(-9)]
public class JSONDataManager : Singleton<JSONDataManager>
{
    public string dataFilePath;
    public bool refresh = false;
    private string _path;
    private DataModel _data;

    public DataModel data => _data;

    protected override void Awake()
    {
        base.Awake();

        _path = Path.Combine(Application.persistentDataPath, dataFilePath + ".json");
        _data = new DataModel();

        if (refresh)
        {
            DeleteFile();
        }

        if (GetData() == null)
        {
            _data.inGameLevel = 1;
            _data.totalMoney = 30;
            _data.onboardingDone = true;
            _data.incomeLevel = 1;
            _data.spawnLevel = 1;
            _data.wallLevel = 1;
            _data.benchCount = 2;
            _data.benchSlotDatas = new List<BenchSlotData>()
            {
                new BenchSlotData()
                {
                    id = 0,
                    isUnlocked = true,
                },
                new BenchSlotData()
                {
                    id = 1,
                    isUnlocked = true,
                }
            };
        }

        SaveData();
    }

    public DataModel GetData()
    {
        if (!File.Exists(_path))
            return null;

        string json = File.ReadAllText(_path);
        _data = JsonUtility.FromJson<DataModel>(json);

        return _data;
    }

    public void SaveData()
    {
        string json = JsonUtility.ToJson(_data, true);
        File.WriteAllText(_path, json);
    }

    public void DeleteFile()
    {
        if (File.Exists(_path))
        {
            File.Delete(_path);
        }
    }
}

[System.Serializable]
public class DataModel
{
    public int inGameLevel;
    public int totalMoney;
    public bool onboardingDone;
    public int incomeLevel;
    public int spawnLevel;
    public int wallLevel;
    public int benchCount;
    public List<BenchSlotData> benchSlotDatas;
}

[System.Serializable]
public class BenchSlotData
{
    public int id;
    public bool isUnlocked;
}
