using UnityEngine;
using UnityEngine.Events;

public class LoreItemCollectible : MonoBehaviour, IInteractable
{
    [SerializeField] LoreItemData loreItemData;
    [SerializeField] Dialogue dialogueOnPickup;

    [SerializeField] UnityEvent OnInteractEnter;
    [SerializeField] UnityEvent OnHoverEnter;
    [SerializeField] UnityEvent OnHoverExit;

    const float OUTLINE_WIDTH = 8;
    private Outline outline;

    private void Awake()
    {
        outline = GetComponent<Outline>();
        outline.OutlineWidth = 0;
    }

    public void InteractEnter()
    {
        if (LoreItemManager.Instance.Collect(loreItemData))
        {
            OnInteractEnter.Invoke();
            DialogueSystem.Instance.PlayDialogue(dialogueOnPickup);
        }

        InspectObjectUI.Instance.Show(loreItemData); // TODO UNCOMMENT ME
        // commented out to test if subtitles work at base
    }

    public void HoverExit()
    {
        OnHoverExit.Invoke();
        outline.OutlineWidth = 0;
    }

    public void HoverEnter()
    {
        OnHoverEnter.Invoke();
        outline.OutlineWidth = OUTLINE_WIDTH;
    }

}
