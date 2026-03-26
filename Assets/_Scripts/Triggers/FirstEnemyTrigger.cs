using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FirstEnemyTrigger : MonoBehaviour
{
    [SerializeField] private InGameEventChannel inGameEventChannel;

    bool isStickmanSend = false;

    void Awake()
    {
        inGameEventChannel.SnappedOnLaneEvent += OnSnappedOnLane;
    }

    void OnDestroy()
    {
        inGameEventChannel.SnappedOnLaneEvent -= OnSnappedOnLane;
    }

    void OnSnappedOnLane(StickmanController stickman, LaneController lane)
    {
        if (!stickman.isEnemy)
        {
            isStickmanSend = true;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out StickmanController stickman) && stickman.isEnemy)
        {
            if (stickman.isFirstEnemy)
            {
                stickman.Stop();
                SpawnManager.Instance.enabled = false;
            }
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (other.TryGetComponent(out StickmanController stickman) && stickman.isEnemy)
        {
            if (stickman.isFirstEnemy && stickman.state == StickmanState.Idle && isStickmanSend)
            {
                enabled = false;
                stickman.Run();
            }
        }
    }
}
