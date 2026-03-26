using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaneManager : Singleton<LaneManager>
{
    [SerializeField] private List<LaneController> _lanes;
    public List<LaneController> lanes => _lanes;

    void Start()
    {
        int index = 0;
        foreach (LaneController lane in _lanes)
        {
            lane.SetMaterial(index);
            index++;
        }
    }
}
