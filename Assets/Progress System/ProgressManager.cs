using System;
using System.Collections.Generic;
using UnityEngine;

// plan
/* kind of reference the badger sett sim job action manager
 * but instead of actions it has completion conditions
 * and instead of jobs it has game progress stages
 * 
 * each stage has 
 * - list of completion conditions
 * - Action callback on enter
 * - Action callback on complete
 * 
 * each ProgressCondition has
 * - public complete()
 * - Action callback on complete
 * - idk what else we'll find out as we go
 * 
 * planned ProgressConditions
 * - Lore Items Collected
 * - Therapy Succeeded
 * 
 * TODO plan to hook up to the save manager
 */

public class ProgressManager
{
    
}

/// <summary>
/// A ProgressStage represents one stage of completion.
/// It stores all the conditions required to complete this stage,
/// as well as some actions n stuff.
/// <br/><br/>
/// When a progress stage is SetActive, it is considered to be the current stage of progress in the game.
/// <br/><br/>
/// The base ProgressStage is abstract. Use subclasses with constructors to create actual progress stages.
/// TODO how to create actual progress stage???
/// </summary>
public abstract class ProgressStage
{
    public Action OnActive = () => { };
    public Action OnComplete = () => { };
    [SerializeField] private List<ProgressCondition> conditions = new List<ProgressCondition>(); // TODO

    public void SetActive()
    {
        for(int i = 0; i < conditions.Count; i++) {
            conditions[i].OnComplete += CheckStageCompletion;
        }
        OnActive();
    }

    private void CheckStageCompletion()
    {
        // TODO
    }

    private void OnStageCompletion()
    {
        for (int i = 0; i < conditions.Count; i++)
        {
            conditions[i].OnComplete -= CheckStageCompletion;
        }
        OnComplete();
        // TODO
    }
}

/* more planning
 * in order to not be monobehavior, ProgressStage needs to check completion every time a condition completes
 * so need another action
 * make sure to unsubscribe it on completion !
 * */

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