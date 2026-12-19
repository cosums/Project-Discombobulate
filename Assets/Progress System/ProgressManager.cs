using System;
using System.Collections.Generic;
using UnityEngine;

// plan
/* 
 * TODO hook up to the save manager
 * save a list of strings that are the names of the stages fully completed so far?
 * might depend on how we receive save data, and on how LoreItemManager receives save data.
 */


public class ProgressManager : MonoBehaviour
{
    /// <summary>
    /// List of all stages of the game. 
    /// The last stage should semantically be a "completed game" stage.
    /// </summary>
    private List<ProgressStage> stages = new List<ProgressStage>();
    private int currentStageIndex = 0;
    public Action<string, string> OnStageChanged = (string previous, string next) => { };

    public static ProgressManager Instance;

    /// <summary>
    /// Create ProgressStages based on the lore item groups in the LoreItemManager.
    /// </summary>
    /// <returns></returns>
    public static List<ProgressStage> CreateStages()
    {
        List<ProgressStage> stages = new List<ProgressStage>();
        List<String> names = LoreItemManager.Instance.GetItemGroupNames();
        foreach(string n in names)
        {
            LoreItemsCollectedProgressCondition itemsCond = new LoreItemsCollectedProgressCondition(n);
            itemsCond.OnComplete += () => {
                SaltMaster.allowedToPlaceSalt = true;
            };

            ProgressStage s = new ProgressStage(n, new List<ProgressCondition> {
                itemsCond,
                new TherapySuccessfulProgressCondition()
            });
            stages.Add(s);
        }

        ProgressStage completed = new ProgressStage("GameComplete", new List<ProgressCondition> { new UncompletableProgressCondition() });
        stages.Add(completed);

        return stages;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            Debug.LogWarning("ProgressManager had 2 instances but should be a singleton");
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        this.stages = CreateStages();
        if (stages.Count <= 0)
        {
            Debug.LogWarning("No progress stages found in ProgressManager");
        }
        foreach (ProgressStage stage in stages)
        {
            stage.OnComplete += () => { Advance(stage.name); };
        }
        stages[0].SetActive();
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

        LoreItemManager.Instance.AdvanceToNextGroup();
        SaltMaster.allowedToPlaceSalt = false;
        currentStageIndex++;
        if(currentStageIndex >= stages.Count )
        {
            Debug.LogWarning($"ProgressManager tried to advance past {previous} but it was the last stage");
            currentStageIndex--;
            return;
        }
        ProgressStage next = stages[currentStageIndex];
        next.SetActive();
        OnStageChanged(prev.name, next.name);
        Debug.Log("Exiting progress stage " + prev.name + ", entering progress stage " + next.name);
        // TODO is that all?
    }

#if UNITY_EDITOR
    [ContextMenu("Debug/Skip to Last Stage")]
    private void SkipToLastStageForTesting()
    {
        if (!Application.isPlaying)
        {
            Debug.LogWarning("Skip to Last Stage is only available in Play mode.");
            return;
        }

        if (stages.Count < 2 || LoreItemManager.Instance == null || DialogueSystem.Instance == null)
        {
            Debug.LogError("Cannot skip to the last stage before progression systems are initialized.");
            return;
        }

        int lastPlayableStage = stages.Count - 2;
        while (currentStageIndex < lastPlayableStage)
        {
            int previousStageIndex = currentStageIndex;
            LoreItemManager.Instance.CompleteCurrentGroupForTesting();
            DialogueSystem.Instance.OnDialogueSuccess.Invoke();

            if (currentStageIndex == previousStageIndex)
            {
                Debug.LogError("Skip to Last Stage could not advance progression.");
                return;
            }
        }

        Debug.Log($"Skipped to {stages[currentStageIndex].name} for testing.");
    }
#endif

    // since I added OnStageChanged idk if I really need these anymore
    // oh well they stay :D
    public int GetCurrentStageIndex() { return currentStageIndex; }
    public int GetFinalStageIndex() { return stages.Count - 1; }
    public int GetPenultimateStageIndex() { return stages.Count - 2; }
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
    /// as it will survive if we add/remove stages, whereas an index won't.
    /// </summary>
    public String name;
    public Action OnActive = () => { };
    public Action OnComplete = () => { };
    private List<ProgressCondition> conditions = new List<ProgressCondition>();

    public ProgressStage(string name, List<ProgressCondition> conditions)
    {
        this.name = name;
        this.conditions = conditions;
    }

    /// <summary>
    /// Initializes the stage so it is ready to start checking things.
    /// </summary>
    public void SetActive()
    {
        for(int i = 0; i < conditions.Count; i++) {
            conditions[i].OnComplete += CheckStageCompletion;
            conditions[i].MarkActive();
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
            conditions[i].UnsubscribeAll();
        }
        OnComplete();
    }
}

/* more planning
 * the desired use is to set each ProgressStage in the editor, along with setting their ProgressConditions in the editor
 * my favorite is with SerializeField, however, because there will be multiple subclasses of ProgressCondition,
 * I don't know how this will work.
 * It's possible I may have to learn the dreaded data objects or whatever they are
 * */