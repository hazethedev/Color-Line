using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class Locker : MonoBehaviour
{
    public int id;
    public bool isUnlocked = false;
    [SerializeField] private Canvas _canvas;
    public Button lockButton;

    public void LockButtonClick()
    {
        transform.DOLocalRotate(new Vector3(540f, 0f, 0f), .4f, RotateMode.LocalAxisAdd)
                .SetEase(Ease.Linear)
                .OnStart(() => 
                {
                    lockButton.enabled = false;
                    GameManager.Instance.UpdateMoney(-GameManager.Instance.settings.benchSlotUnlockPrice);
                })
                .OnComplete(() => BenchManager.Instance.AddBench(transform));

        GameManager.Instance.inGameEventChannel.RaiseUnlockButtonClickEvent(this);
    }
}
