using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class TestAnimationScript : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private List<string> names;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (!animator.GetAnimatorTransitionInfo(0).Equals(null))
        {
            Debug.Log("Transitioning ");
            
        }
        foreach (string name in names)
        {
            bool b = animator.GetCurrentAnimatorStateInfo(0).IsName(name);
            if(b)
            {
                Debug.Log("In State " + name);
            }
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
            animator.SetTrigger("StartEnding");
            animator.SetBool("StartEnding", true);
        }

    }
}
