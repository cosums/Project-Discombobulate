using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TitleScreenScript : MonoBehaviour
{
    [SerializeField]
    private Canvas titleScreen;
    [SerializeField]
    private Canvas saveScreen;
    [SerializeField]
    private Canvas settingsScreen;

    [SerializeField]
    private Button newGameButton;
    [SerializeField]
    private Button contGameButton;
    [SerializeField]
    private Button loadGameButton;
    [SerializeField]
    private Button settingsButton;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Add event listeners
        newGameButton.onClick.AddListener(OnNewClick);
        contGameButton.onClick.AddListener(OnContClick);
        loadGameButton.onClick.AddListener(OnLoadClick);
        settingsButton.onClick.AddListener(OnSettingsClick);
    }

    void OnNewClick()
    {
        Debug.Log("Button clicked!");
        saveScreen.enabled = true;
        titleScreen.enabled = false;
        settingsScreen.enabled = false;
    }

    void OnContClick()
    {
        Debug.Log("Button clicked!");
        saveScreen.enabled = true;
        titleScreen.enabled = false;
        settingsScreen.enabled = false;
    }
    
    void OnLoadClick()
    {
        Debug.Log("Button clicked!");
        saveScreen.enabled = true;
        titleScreen.enabled = false;
        settingsScreen.enabled = false;
    }

    void OnSettingsClick()
    {
        Debug.Log("Button clicked!");
        saveScreen.enabled = false;
        titleScreen.enabled = false;
        settingsScreen.enabled = true;
    }

}
