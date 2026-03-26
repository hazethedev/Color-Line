using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class WallTrigger : MonoBehaviour
{
    public WallTriggerEnter wallTriggerEnter;
    public WallTriggerStay wallTriggerStay;
    public WallTriggerExit wallTriggerExit;

    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out StickmanController stickman))
        {
            wallTriggerEnter?.Invoke(stickman);
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (other.TryGetComponent(out StickmanController stickman))
        {
            wallTriggerStay?.Invoke(stickman);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out StickmanController stickman))
        {
            wallTriggerExit?.Invoke(stickman);
        }
    }
}

[System.Serializable]
public class WallTriggerEnter : UnityEvent<StickmanController>
{

}

[System.Serializable]
public class WallTriggerStay : UnityEvent<StickmanController>
{

}

[System.Serializable]
public class WallTriggerExit : UnityEvent<StickmanController>
{

}
