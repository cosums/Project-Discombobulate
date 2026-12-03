using System;

public abstract class ProgressCondition
{
    private bool _isComplete = false;
    public Action OnComplete = () => { };

    /// <summary>
    /// Reports whether this progress condition is complete.
    /// </summary>
    /// <returns></returns>
    public virtual bool IsComplete()
    {
        return _isComplete;
    }

    /// <summary>
    /// Sets this progress condition as complete and calls the OnComplete Action.
    /// </summary>
    protected virtual void MarkComplete()
    {
        _isComplete = true;
        OnComplete();
    }

    /// <summary>
    /// Unsubscribes from any Actions that this condition subscribed to
    /// </summary>
    public virtual abstract void UnsubscribeAll(); // TODO call detach on Stage completion
}

public class LoreItemsCollectedProgressCondition : ProgressCondition
{
    private string _groupToComplete;
    public LoreItemsCollectedProgressCondition(string itemGroupName) { 
        _groupToComplete = itemGroupName;

        LoreItemManager.Instance.OnCollectionCompleted += onCollectionCompletedAttachment;
    }

    private string getGroup()
    {
        return _groupToComplete;
    }

    private void onCollectionCompletedAttachment(string name)
    {
        if (name == getGroup())
        {
            MarkComplete();
        }
    }

    override public void UnsubscribeAll()
    {
        LoreItemManager.Instance.OnCollectionCompleted -= onCollectionCompletedAttachment;
    }
}

// TODO
public class TherapySuccessfulProgressCondition : ProgressCondition
{
    public TherapySuccessfulProgressCondition()
    {
        DialogueSystem.Instance.OnDialogueSuccess += MarkComplete;
    }

    public override void UnsubscribeAll()
    {
        DialogueSystem.Instance.OnDialogueSuccess -= MarkComplete;
    }
}