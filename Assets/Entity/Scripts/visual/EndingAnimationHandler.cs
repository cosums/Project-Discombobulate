using Unity.VisualScripting;
using UnityEngine;

public class EndingAnimationHandler : MonoBehaviour
{
    [SerializeField] Animator animator;
    private string TRIGGER_NAME_INIT = "ForceRelaxed";
    private string TRIGGER_NAME_END = "StartEnding";
    [SerializeField] GameObject vfx;
    [SerializeField] float secondsUntilSpawnVFX = 0.8f;
    [SerializeField] float secondsUntilRemoveVFX = 0.75f;
    private float elapsedTime = 0f;
    private bool initialized = false;
    private bool started = false;
    private bool triggered = false;
    [SerializeField] GameObject eyeL;
    [SerializeField] GameObject eyeR;

    public void TriggerEndingAnimation()
    {
        started = true;
        animator.SetTrigger(TRIGGER_NAME_INIT);
    }

    private void Start()
    {
        if(!animator)
        {
            Debug.LogWarning("Animator not set in EndingAnimationHandler");
        }
        if (!vfx)
        {
            Debug.LogWarning("VFX not set in EndingAnimationHandler");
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

        if(elapsedTime > 0.001f && !triggered)
        {
            triggered = true;
            animator.SetTrigger(TRIGGER_NAME_END);
        }

        if(elapsedTime > secondsUntilSpawnVFX && elapsedTime < secondsUntilSpawnVFX+secondsUntilRemoveVFX)
        {
            vfx.SetActive(true);
            eyeL.SetActive(false);
            eyeR.SetActive(false);
        } else
        {
            vfx.SetActive(false);
        }
    }
}
