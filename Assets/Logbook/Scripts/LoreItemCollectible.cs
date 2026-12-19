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
            if (dialogueOnPickup != null)
            {
                DialogueSystem.Instance.PlayDialogue(dialogueOnPickup);
            }
        }

        InspectObjectUI.Instance.Show(loreItemData);

        InteractTextUI.Instance.HideText();
    }

    public void HoverExit()
    {
        OnHoverExit.Invoke();
        outline.OutlineWidth = 0;
        InteractTextUI.Instance.HideText();
    }

    public void HoverEnter()
    {
        OnHoverEnter.Invoke();
        outline.OutlineWidth = OUTLINE_WIDTH;
        InteractTextUI.Instance.SetText("[E] " + "Inspect");
    }

}
