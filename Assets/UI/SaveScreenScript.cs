using UnityEngine;
using UnityEngine.UI;

public class SaveScreenScript : MonoBehaviour
{
    [SerializeField] private Canvas saveScreen;
    [SerializeField] private Canvas titleScreen;

    [SerializeField] private Button backButton;
    [SerializeField] private FileItemUI fileItem;

    void Start()
    {
        backButton.onClick.AddListener(OnBackClick);
        RefreshUI();
    }

    public void RefreshUI()
    {
        if (SaveManager.Instance != null && SaveManager.Instance.CurrentSave != null)
        {
            fileItem.gameObject.SetActive(true);
            fileItem.Setup(SaveManager.Instance.CurrentSave, slotIndex: 0);
        }
    }

    void OnBackClick()
    {
        titleScreen.enabled = true;
        saveScreen.enabled = false;
    }
}
