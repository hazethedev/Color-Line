using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(menuName = "Event Channels/In Game Event Channel")]
public class InGameEventChannel : ScriptableObject
{
    // Game states
    public UnityAction GameStartedEvent;
    public UnityAction LevelStartedEvent;
    public UnityAction LevelAccomplishedEvent;
    public UnityAction LevelFailedEvent;

    public UnityAction<int> MoneyUpdatedEvent;

    public UnityAction<int> EnemyWallHealthChangedEvent;
    public UnityAction<int> PlayerWallHealthChangedEvent;
    public UnityAction<StickmanController, StickmanController> EnemyLevelDecreasedEvent;

    public UnityAction<StickmanController, StickmanState, StickmanState> StickmanStateChangedEvent;
    public UnityAction<StickmanController> DragStartEvent;
    public UnityAction<StickmanController> DragEvent;
    public UnityAction<StickmanController> DragEndEvent;
    public UnityAction<StickmanController> SnappedEvent;

    public UnityAction<StickmanController, LaneController> SnappedOnLaneEvent;
    public UnityAction<StickmanController> SpawnedEnemyEvent;

    public UnityAction<Locker> UnlockButtonClickEvent;

    public void RaiseGameStartedEvent()
    {
        GameStartedEvent?.Invoke();
    }

    public void RaiseLevelStartedEvent()
    {
        LevelStartedEvent?.Invoke();
    }

    public void RaiseLevelAccomplishedEvent()
    {
        LevelAccomplishedEvent?.Invoke();
    }

    public void RaiseLevelFailedEvent()
    {
        LevelFailedEvent?.Invoke();
    }

    public void RaiseMoneyUpdatedEvent(int updateAmount)
    {
        MoneyUpdatedEvent?.Invoke(updateAmount);
    }

    public void RaisePlayerWallHealthChangedEvent(int amount)
    {
        PlayerWallHealthChangedEvent?.Invoke(amount);
    }

    public void RaiseEnemyLevelDecreasedEvent(StickmanController ally, StickmanController enemy)
    {
        EnemyLevelDecreasedEvent?.Invoke(ally, enemy);
    }

    public void RaiseEnemyWallHealthChangedEvent(int amount)
    {
        EnemyWallHealthChangedEvent?.Invoke(amount);
    }

    public void RaiseStickmanStateChangedEvent(StickmanController stickman, StickmanState current, StickmanState previous)
    {
        StickmanStateChangedEvent?.Invoke(stickman, current, previous);
    }

    public void RaiseDragStartEvent(StickmanController stickman)
    {
        DragStartEvent?.Invoke(stickman);
    }

    public void RaiseDragEvent(StickmanController stickman)
    {
        DragEvent?.Invoke(stickman);
    }

    public void RaiseDragEndEvent(StickmanController stickman)
    {
        DragEndEvent?.Invoke(stickman);
    }

    public void RaiseSnappedEvent(StickmanController stickman)
    {
        SnappedEvent?.Invoke(stickman);
    }

    public void RaiseSnappedOnLaneEvent(StickmanController stickman, LaneController lane)
    {
        SnappedOnLaneEvent?.Invoke(stickman, lane);
    }

    public void RaiseSpawnedEnemyEvent(StickmanController enemy)
    {
        SpawnedEnemyEvent?.Invoke(enemy);
    }

    public void RaiseUnlockButtonClickEvent(Locker benchSlot)
    {
        UnlockButtonClickEvent?.Invoke(benchSlot);
    }
}
