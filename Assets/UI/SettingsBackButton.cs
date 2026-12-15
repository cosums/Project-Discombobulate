using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsBackButton : MonoBehaviour
{
    [SerializeField]
    private Canvas prevScreen;
    [SerializeField]
    private Canvas settingsScreen;

    [SerializeField]
    private Button backButton;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        backButton.onClick.AddListener(onBackClick);
    }

    void onBackClick()
    {
        Debug.Log("Button clicked!");
        prevScreen.enabled = true;
        settingsScreen.enabled = false;
    }
}
