using System;
using Unity.VisualScripting;
using UnityEngine;

public class EndingAnimationHandler : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] EntityController controller;
    //private string TRIGGER_NAME_INIT = "ForceRelaxed";
    private string TRIGGER_NAME_END = "StartEnding";
    [SerializeField] GameObject vfxPrefab;
    [SerializeField] float secondsUntilSpawnVFX = 0.8f;
    [SerializeField] float secondsUntilRemoveVFX = 0.75f;
    private float elapsedTime = 0f;
    private bool initialized = false;
    private bool started = false;
    private bool triggered = false;
    private bool spawned = false;
    private bool creditsTransitionStarted = false;
    private GameObject instance;
    [SerializeField] GameObject eyeL;
    [SerializeField] GameObject eyeR;
    [SerializeField] GameObject attackHandler;
    [SerializeField] GameObject idleHandler;
    [SerializeField] GameObject shadowVfx;

    public void TriggerEndingAnimation()
    {
        started = true;
        //animator.SetTrigger(TRIGGER_NAME_INIT);
        if(attackHandler != null) attackHandler.SetActive(false);
        if (attackHandler != null) idleHandler.SetActive(false);
    }

    private void Start()
    {
        if(!animator)
        {
            Debug.LogWarning("Animator not set in EndingAnimationHandler");
        }
        if (!vfxPrefab)
        {
            Debug.LogWarning("VFX prefab not set in EndingAnimationHandler");
        }
    }

    private void init()
    {
        initialized = true;
        int i = ProgressManager.Instance.GetPenultimateStageIndex();
        // Debug.Log(i);
        ProgressStage stage = ProgressManager.Instance.GetStage(i);
        if (stage == null)
        {
            Debug.LogWarning("Unable to find stage in EndingAnimationHandler");
            return;
        }
        stage.OnComplete += TriggerEndingAnimation;
    }

    private void Update()
    {
        if(!initialized)
        {
            init();
        }

        if (!started) return;

        elapsedTime += Time.deltaTime;

        if (elapsedTime > 0.001f && !triggered)
        {
            triggered = true;
            animator.SetTrigger(TRIGGER_NAME_END);
            controller.ChangeBehavior(new StayBehavior(controller.transform.position));
        }

        if(elapsedTime > secondsUntilSpawnVFX && elapsedTime < secondsUntilSpawnVFX+secondsUntilRemoveVFX)
        {
            eyeL.SetActive(false);
            eyeR.SetActive(false);
            shadowVfx.SetActive(false);
            if(!spawned)
            {
                spawned = true;
                instance = Instantiate(vfxPrefab);
                instance.transform.position = transform.position;
                instance.SetActive(true);
            }
        } else
        {
            if(instance != null)
            {
                instance.SetActive(false);
            }
        }

        if (!creditsTransitionStarted &&
            elapsedTime >= secondsUntilSpawnVFX + secondsUntilRemoveVFX)
        {
            creditsTransitionStarted = true;
            if (SceneFader.Instance == null)
            {
                Debug.LogError("[EndingAnimationHandler] Cannot load credits because SceneFader is missing.");
                return;
            }

            SceneFader.Instance.FadeToScene("Credits");
        }
    }
}
