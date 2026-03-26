using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaneCatcher : MonoBehaviour
{
    [SerializeField] private LayerMask laneLayerMask;
    Transform _hitTransform;
    public Transform hitTransform => _hitTransform;

    void Update()
    {
        Vector3 origin = transform.position;
        origin.z += 2.5f;
        origin.y -= 10f;
        if (Physics.Raycast(origin, Vector3.up, out RaycastHit hit, 10f, laneLayerMask, QueryTriggerInteraction.Collide))
        {
            _hitTransform = hit.transform;
        }
        else
        {
            _hitTransform = null;
        }
    }
}
