using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallDestructionTrigger : MonoBehaviour
{
    [SerializeField] private List<Collider> wallParts;

    Queue<Collider> wallPartQueue;

    void Start()
    {
        wallPartQueue = new Queue<Collider>();

        wallParts.ForEach(wallPart => 
        {
            if (wallPart.attachedRigidbody)
            {
                wallPart.attachedRigidbody.isKinematic = true;
            }

            wallPart.isTrigger = true;

            wallPartQueue.Enqueue(wallPart);
        });
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out StickmanController stickman) && stickman.state == StickmanState.JumpAttack)
        {
            if (wallPartQueue.Count > 0)
            {
                Collider coll = wallPartQueue.Dequeue();

                if (coll.attachedRigidbody)
                {
                    coll.attachedRigidbody.isKinematic = false;
                }

                coll.isTrigger = false;
            }
        }
    }
}
