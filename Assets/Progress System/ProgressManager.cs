using System;
using System.Collections.Generic;
using UnityEngine;

// plan
/* kind of reference the badger sett sim job action manager
 * but instead of actions it has completion conditions
 * and instead of jobs it has game progress stages
 * 
 * planned ProgressConditions
 * - Lore Items Collected
 * - Therapy Succeeded
 * 
 * TODO plan to hook up to the save manager
 */

public class ProgressManager : MonoBehaviour
{
    /// <summary>
    /// List of all stages of the game. 
    /// The last stage should semantically be a "completed game" stage.
    /// </summary>
    [SerializeField] private List<ProgressStage> stages = new List<ProgressStage>();
    private int currentStageIndex = 0;

    public static ProgressManager Instance;
    public Action<string, string> OnStageChanged = (string previous, string next) => { };

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            Debug.LogWarning("ProgressManager had 2 instances but should be a singleton");
            return;
        }

        Instance = this;

        if(stages.Count <= 0)
        {
            Debug.LogWarning("No progress stages found in ProgressManager");
        }
        foreach(ProgressStage stage in stages)
        {
            stage.OnComplete += () => { Advance(stage.name); };
        }
    }

    private void Advance(string previous)
    {
        ProgressStage prev = stages[currentStageIndex];
        prev.OnComplete -= () => { Advance(prev.name); };
        if (prev.name != previous)
        {
            Debug.LogWarning($"Completed stage {previous} did not match current stage {prev.name}! Wtf happened!");
            //return; idek what you chould do here
            // well if thats the case then actually i do know what to do
            throw new Exception($"Completed stage {previous} did not match current stage {prev.name}! Something has gone horribly wrong");
        }

        currentStageIndex++;
        if(currentStageIndex >= stages.Count )
        {
            Debug.LogWarning($"ProgressManager tried to advance past {previous} but it was the last stage");
            return;
        }
        ProgressStage next = stages[currentStageIndex];
        next.SetActive();
        OnStageChanged(prev.name, next.name);
        // TODO is that all?
    }

    // since I added OnStageChanged idk if I really need these anymore
    // oh well they stay :D
    public int GetCurrentStageIndex() { return currentStageIndex; }
    public int GetFinalStageIndex() { return stages.Count - 1; }
    public ProgressStage GetCurrentStage() { return stages[currentStageIndex];}
    public ProgressStage GetStageByName(string name) { return stages.Find(x => x.name == name); }
    public ProgressStage GetStage(int index) {
        if (index < 0 || index >= stages.Count) return null;
        return stages[index];
    }
}

/// <summary>
/// A ProgressStage represents one stage of completion.
/// It stores all the conditions required to complete this stage,
/// as well as some actions n stuff.
/// <br/><br/>
/// When a progress stage is SetActive, it is considered to be the current stage of progress in the game.
/// </summary>
public class ProgressStage
{
    /// <summary>
    /// Unique and human-readable name for this stage. Use this for referencing stuff, 
    /// as it will survive if we add/remove stages, whereas an index.
    /// </summary>
    [SerializeField] public String name;
    public Action OnActive = () => { };
    public Action OnComplete = () => { };
    [SerializeField] private List<ProgressCondition> conditions = new List<ProgressCondition>(); // TODO

    /// <summary>
    /// Initializes the stage so it is ready to start checking things.
    /// </summary>
    public void SetActive()
    {
        for(int i = 0; i < conditions.Count; i++) {
            conditions[i].OnComplete += CheckStageCompletion;
        }
        OnActive();
    }

    /// <summary>
    /// Checks if all ProgressConditions have been fulfilled. Starts completion if they have.
    /// This is checked whenever a ProgressCondition gets completed.
    /// </summary>
    private void CheckStageCompletion()
    {
        bool isComplete = true;
        foreach(ProgressCondition condition in conditions)
        {
            isComplete &= condition.IsComplete();
        }

        if(isComplete)
        {
            OnStageCompletion();
            // TODO anything else here?
        }
    }

    /// <summary>
    /// Does anything needed to complete the stage. Calls its own action, unsubscribes subscribed actions
    /// </summary>
    private void OnStageCompletion()
    {
        for (int i = 0; i < conditions.Count; i++)
        {
            conditions[i].OnComplete -= CheckStageCompletion;
        }
        OnComplete();
        // TODO anything else here?
    }
}

/* more planning
 * the desired use is to set each ProgressStage in the editor, along with setting their ProgressConditions in the editor
 * my favorite is with SerializeField, however, because there will be multiple subclasses of ProgressCondition,
 * I don't know how this will work.
 * It's possible I may have to learn the dreaded data objects or whatever they are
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