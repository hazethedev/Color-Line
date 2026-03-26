using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaneController : MonoBehaviour
{
    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private Transform enemySnapPoint;
    public Transform EnemySnapPoint => enemySnapPoint;
    public int inGameMaterialId { get; private set; }

    List<StickmanController> runners;
    List<StickmanController> enemyRunners;

    void Start()
    {
        runners = new List<StickmanController>();
        enemyRunners = new List<StickmanController>();
    }

    public void SetMaterial(int inGameMaterialId)
    {
        this.inGameMaterialId = inGameMaterialId;
        meshRenderer.material = MaterialProvider.Instance.GetMaterial(inGameMaterialId).material;
    }

    public void AddRunner(StickmanController stickman, bool isEnemy)
    {

        //runners.Add(stickman);

        //StickmanController enemy = ObjectPooler.Instance.SpawnFromPool("stickman", enemySnapPoint.position, Quaternion.identity, false)
        //    .GetComponent<StickmanController>();
        //enemy.AsEnemy(5);

        //int randomMatIndex = Random.Range(0, MaterialProvider.Instance.inGameMaterials.Count);
        //enemy.SetMaterial(randomMatIndex);

        //enemy.gameObject.SetActive(true);
        //enemy.SetLane(this);
        //enemyRunners.Add(enemy);

        //stickman.Run();
        //enemy.Run();

        if (isEnemy)
        {
            enemyRunners.Add(stickman);
            stickman.Run();
        }
        else
        {
            runners.Add(stickman);
            stickman.Run();
        }
    }

    public void RemoveRunner(StickmanController stickman, bool isEnemy)
    {
        if (isEnemy && enemyRunners.Exists(enemy => enemy == stickman))
        {
            enemyRunners.Remove(stickman);
        }
        else
        {
            if (runners.Exists(runner => runner == stickman))
            {
                runners.Remove(stickman);
            }
        }
    }
}
