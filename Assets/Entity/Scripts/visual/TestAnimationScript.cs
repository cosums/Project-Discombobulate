using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class TestAnimationScript : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private EndingAnimationHandler endingAnimationHandler;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(endingAnimationHandler == null)
        {
            endingAnimationHandler = GetComponent< EndingAnimationHandler>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!animator.GetAnimatorTransitionInfo(0).Equals(null))
        {
            Debug.Log("Transitioning ");
            
        }

        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            Debug.Log("pressed q");
            animator.SetTrigger("ForceRelax");
            animator.SetBool("ForceRelax", true);
        }
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            Debug.Log("pressed e");
            if(endingAnimationHandler != null)
            {
                endingAnimationHandler.TriggerEndingAnimation();
                return;
            }
            animator.SetTrigger("StartEnding");
            animator.SetBool("StartEnding", true);
        }

    }
}
