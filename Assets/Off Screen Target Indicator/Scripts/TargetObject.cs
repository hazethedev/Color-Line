using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TargetObject : MonoBehaviour
{
    public Color color = Color.red;
    public Sprite inScreenImage, offScreenImage;
    public bool initOnStart = false;
    public TargetIndicator indicator { get; private set; }
    void Start()
    {
        if (initOnStart)
        {
            Init();
        }
    }

    public void Init()
    {
        indicator = UIManager.Instance.AddTargetIndicator(gameObject, color, inScreenImage, offScreenImage);
    }

    public void Remove()
    {
        UIManager.Instance.RemoveTargetIndicator(indicator);
    }
}
