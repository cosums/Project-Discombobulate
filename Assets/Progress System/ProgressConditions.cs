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
    public LoreItemsCollectedProgressCondition(string itemGroupName) { 
        // TODO get item group from name
        // TODO attach CheckItemGroup to LoreItemManager.OnCollectionChanged
        // TODO change MarkComplete to detach the above
    }

    // TODO create CheckItemGroup that calls MarkComplete if it is correct & complete
}

// TODO
public class TherapySuccessfulProgressCondition : ProgressCondition
{

}