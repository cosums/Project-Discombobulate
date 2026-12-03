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
}

// TODO
public class LoreItemsCollectedProgressCondition : ProgressCondition
{
    private string _groupToComplete;
    public LoreItemsCollectedProgressCondition(string itemGroupName) { 
        _groupToComplete = itemGroupName;

        LoreItemManager.Instance.OnCollectionCompleted += (string name) => { 
            if(name == _groupToComplete)
            {
                MarkComplete();
            }
        }
    }

    // TODO detach from OnCollectionCompleted later somehow?
}

// TODO
public class TherapySuccessfulProgressCondition : ProgressCondition
{

}