using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsUIScript : MonoBehaviour
{
    [SerializeField] 
    private Canvas pauseUI;
    [SerializeField] 
    private Canvas settingsUI;
    [SerializeField]
    private Button settingsButton;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        settingsButton.onClick.AddListener(OnSettingsClick);
    }

    void OnSettingsClick()
    {
        Debug.Log("Button clicked!");
        pauseUI.enabled = false;
        settingsUI.enabled = true;
    }
}
