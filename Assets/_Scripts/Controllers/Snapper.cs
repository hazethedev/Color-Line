using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Snapper : MonoBehaviour
{
    [SerializeField] private Transform _snapPoint;
    public bool lockAfterSnap = false;
    public Vector3 snapPoint => _snapPoint.position;

    void Start()
    {
        _snapPoint = _snapPoint == null ? transform : _snapPoint;
    }
}
