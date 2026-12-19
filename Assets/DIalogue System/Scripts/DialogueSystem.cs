using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DialogueSystem : MonoBehaviour
{
    [SerializeField] DialogueUIPanel dialogUI;

    Coroutine currentRoutine;
    readonly List<AudioSource> currentVoices = new List<AudioSource>();
    bool waitingForChoice;

    public static DialogueSystem Instance { get; private set; }
    public bool IsPlaying => currentRoutine != null || waitingForChoice;

    public Action OnDialogueSuccess = () => { };

    
    public Dialogue TestDialogue;
    [SerializeField] private Dialogue[] therapySessionDialogues = new Dialogue[4];

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(transform.root.gameObject);
            return;
        }

        Instance = this;
    }

    void OnEnable()
    {
        GameManager.OnStateEntered += HandleTestSummon;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        GameManager.OnStateEntered -= HandleTestSummon;
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (Instance != this) return;
        if (mode != LoadSceneMode.Single) return;
        StopDialogue();
    }

    public void PlayDialogue(Dialogue dialogue)
    {
        if (dialogue == null)
        {
            Debug.LogWarning("[DialogueSystem] Cannot play a missing dialogue.");
            return;
        }

        StopDialogue();
        dialogUI.ShowUI(true);
        currentRoutine = StartCoroutine(PlayRoutine(dialogue));
    }

    public void StopDialogue(bool clearUI = true)
    {
        if (currentRoutine != null)
        {
            StopCoroutine(currentRoutine);
            currentRoutine = null;
        }

        StopCurrentVoices();
        waitingForChoice = false;

        if (clearUI && dialogUI != null)
        {
            dialogUI.ClearUI();
            dialogUI.ShowUI(false);
        }
            
    }

    IEnumerator PlayRoutine(Dialogue dialogue)
    {
        // Ensure even an empty dialogue completes after its coroutine has been assigned.
        yield return null;

        foreach (var line in dialogue.GetLines())
        {
            // Debug.Log("[Dialogue]: " + line.dialogLine);
            if (dialogUI == null) break;
            GameObject lineObj = dialogUI.AddLine(line.dialogLine);

            if (line.dialogAudio != null)
            {
                currentVoices.Add(AudioManager.Instance.PlayOneShotTracked(line.dialogAudio, 2));

                yield return new WaitForSeconds(line.clipLength == 0 ? line.dialogAudio.length : line.clipLength);
            }
            else
            {
                yield return new WaitForSeconds(3);
            }

            lineObj.SetActive(false);
            Destroy(lineObj);
        }

        currentRoutine = null;

        if (dialogue.endingChoice != null) {
           waitingForChoice = true;
           HandleChoiceSetup(dialogue.endingChoice);
        } else {
           dialogUI.ShowUI(false);
        }

        if (dialogue.result == DialogueResult.Death)
        {
            AttackHandler.KillPlayer();
            yield break;
        }

        if (dialogue.result == DialogueResult.HappyHappyHappy)
        {
            GameManager.Instance.ChangeState(GameState.Playing);
            OnDialogueSuccess?.Invoke(); // idk if this is the right place i havent wrote iterators in 3000 years
            
            yield break;
        }
    }

    private void HandleChoiceSetup(DialogueChoice choice)
    {
        foreach (var option in choice.dialogueChoices)
        {
            dialogUI.AddOption(option.dialogLine, () => HandleChoice(option.nextDialogue));
        }
    }

    private void HandleChoice(Dialogue next)
    {
        PlayDialogue(next);
    }

    private void StopCurrentVoices()
    {
        foreach (AudioSource voice in currentVoices)
        {
            if (voice == null) continue;
            voice.Stop();
            Destroy(voice.gameObject);
        }
        currentVoices.Clear();
    }

    private void HandleTestSummon(GameState state) {
        if (state != GameState.Therapy) return;

        Dialogue dialogueToPlay = TestDialogue;
        if (ProgressManager.Instance != null)
        {
            int sessionIndex = ProgressManager.Instance.GetCurrentStageIndex();
            if (therapySessionDialogues == null ||
                sessionIndex < 0 ||
                sessionIndex >= therapySessionDialogues.Length)
            {
                Debug.LogError($"[DialogueSystem] No therapy dialogue configured for progress stage {sessionIndex}.");
                return;
            }

            dialogueToPlay = therapySessionDialogues[sessionIndex];
            if (dialogueToPlay == null)
            {
                Debug.LogError($"[DialogueSystem] Therapy dialogue for progress stage {sessionIndex} is missing.");
                return;
            }
        }

        PlayDialogue(dialogueToPlay);
    }
}