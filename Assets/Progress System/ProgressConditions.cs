using System;
using UnityEngine;

public abstract class ProgressCondition
{
    protected bool _isComplete = false;
    protected bool _isActive = false;
    public Action OnComplete = () => { };

    /// <summary>
    /// Allows this ProgressCondition to start checking for whether it is complete.
    /// </summary>
    public virtual void MarkActive()
    {
        _isActive = true;
    }

    /// <summary>
    /// Reports whether this progress condition is complete.
    /// </summary>
    /// <returns></returns>
    public virtual bool IsComplete()
    {
        if(!_isActive) return false;
        return _isComplete;
    }

    /// <summary>
    /// Sets this progress condition as complete and calls the OnComplete Action.
    /// </summary>
    protected virtual void MarkComplete()
    {
        if (!_isActive) return;

        _isComplete = true;
        OnComplete();
    }

    /// <summary>
    /// Unsubscribes from any Actions that this condition subscribed to
    /// </summary>
    public abstract void UnsubscribeAll();
}

public class UncompletableProgressCondition : ProgressCondition
{
    override public void UnsubscribeAll() { }
    protected override void MarkComplete()
    {
        Debug.LogWarning("Tried to mark an UncompletableProgressCondition as complete");
    }
}

public class LoreItemsCollectedProgressCondition : ProgressCondition
{
    string _groupToComplete;
    public LoreItemsCollectedProgressCondition(string itemGroupName) { 
        _groupToComplete = itemGroupName;

        //LoreItemManager.OnCollectionCompleted += onCollectionCompletedAttachment;
    }

    public override void MarkActive()
    {
        LoreItemManager.OnCollectionCompleted += onCollectionCompletedAttachment;
        base.MarkActive();
    }

    private string getGroup()
    {
        return _groupToComplete;
    }

    private void onCollectionCompletedAttachment(string name)
    {
        if (!_isActive) return;
        if (name == getGroup())
        {
            Debug.Log("Correct collection completed :)");
            MarkComplete();
        } else
        {
            Debug.LogWarning("Item collection " + name + " was completed at a progress stage where it was not expected");
        }
    }

    override public void UnsubscribeAll()
    {
        LoreItemManager.OnCollectionCompleted -= onCollectionCompletedAttachment;
    }
}

public class TherapySuccessfulProgressCondition : ProgressCondition
{
    public TherapySuccessfulProgressCondition() { }

    public override void MarkActive()
    {
        DialogueSystem.Instance.OnDialogueSuccess += MarkComplete;
        base.MarkActive();
    }

    public override void UnsubscribeAll()
    {
        DialogueSystem.Instance.OnDialogueSuccess -= MarkComplete;
    }
}