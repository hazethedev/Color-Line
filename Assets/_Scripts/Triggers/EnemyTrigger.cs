using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class EnemyTrigger : MonoBehaviour
{
    public EnemyTriggerEnterEvent enemyTriggerEnterEvent;
    public EnemyTriggerStayEvent enemyTriggerStayEvent;
    public EnemyTriggerExitEvent enemyTriggerExitEvent;

    public EnemyTriggerEnterEvent allyTriggerEnterEvent;
    public EnemyTriggerStayEvent  allyTriggerStayEvent;
    public EnemyTriggerExitEvent  allyTriggerExitEvent;

    [SerializeField] private StickmanController parent;

    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out StickmanController stickman))
        {
            if (stickman.isEnemy != parent.isEnemy)
            {
                enemyTriggerEnterEvent?.Invoke(stickman);
            }
            else
            {
                allyTriggerEnterEvent?.Invoke(stickman);
            }
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (other.TryGetComponent(out StickmanController stickman))
        {
            if (stickman.isEnemy != parent.isEnemy)
            {
                enemyTriggerStayEvent?.Invoke(stickman);
            }
            else
            {
                allyTriggerStayEvent?.Invoke(stickman);
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out StickmanController stickman))
        {
            if (stickman.isEnemy != parent.isEnemy)
            {
                enemyTriggerExitEvent?.Invoke(stickman);
            }
            else
            {
                allyTriggerExitEvent?.Invoke(stickman);
            }
        }
    }
}

[System.Serializable]
public class EnemyTriggerEnterEvent : UnityEvent<StickmanController>
{

}

[System.Serializable]
public class EnemyTriggerStayEvent : UnityEvent<StickmanController>
{

}

[System.Serializable]
public class EnemyTriggerExitEvent : UnityEvent<StickmanController>
{

}

[System.Serializable]
public class AllyTriggerEnterEvent : UnityEvent<StickmanController>
{

}

[System.Serializable]
public class AllyTriggerStayEvent : UnityEvent<StickmanController>
{

}

[System.Serializable]
public class AllyTriggerExitEvent : UnityEvent<StickmanController>
{

}
