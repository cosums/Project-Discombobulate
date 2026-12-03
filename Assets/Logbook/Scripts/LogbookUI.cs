using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class LogbookUI : MonoBehaviour
{
    [SerializeField] GameObject parent;
    [SerializeField] private List<LoreItemButtonUI> loreItemButtons = new List<LoreItemButtonUI>();
    private bool showUI = false;


    private void Awake()
    {
        PopulateItemButtonList();
    }

    private void Update()
    {
        // TODO: move input logic to a centralized script
        if (Keyboard.current.tabKey.wasPressedThisFrame)
        {
            if (GameManager.Instance.CurrentState != GameState.Playing) return;
            
            showUI = !showUI;
            SetActive(showUI);
            PlayerController.CanMove = !showUI;
            if (showUI) GameManager.Instance.ChangeState(GameState.Paused);
            else GameManager.Instance.ChangeState(GameState.Playing);
        }
    }

    private void OnEnable()
    {
        LoreItemManager.OnCollectionChanged += UpdateLogbookUI;
        UpdateLogbookUI();
    }

    private void OnDisable()
    {
        LoreItemManager.OnCollectionChanged -= UpdateLogbookUI;
    }

    private void PopulateItemButtonList()
    {
        loreItemButtons.Clear();
        loreItemButtons.AddRange(GetComponentsInChildren<LoreItemButtonUI>(true));

        foreach (LoreItemButtonUI button in loreItemButtons)
        {
            button.UpdateButton(button.ItemData, false);
        }
    }

    private void UpdateLogbookUI()
    {
        if (LoreItemManager.Instance == null) return;

        foreach (var button in loreItemButtons)
        {
            bool collected = LoreItemManager.Instance.HasCollected(button.ItemData);
            button.UpdateButton(button.ItemData, collected);
        }
    }

    public void SetActive(bool enabled)
    {
        parent.SetActive(enabled);
    }
}