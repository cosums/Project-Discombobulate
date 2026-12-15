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

    public Button QuitButton;

    public GameObject ContentWarning;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Add event listeners
        newGameButton.onClick.AddListener(OnNewClick);
        contGameButton.onClick.AddListener(OnContClick);
        loadGameButton.onClick.AddListener(OnLoadClick);
        settingsButton.onClick.AddListener(OnSettingsClick);
        QuitButton.onClick.AddListener(OnQuit);

        ContentWarning.SetActive(!GameManager.Instance.RanFirstLoad);
        GameManager.Instance.RanFirstLoad = true;
    }

    void OnDestroy()
    {
        newGameButton.onClick.RemoveListener(OnNewClick);
        contGameButton.onClick.RemoveListener(OnContClick);
        loadGameButton.onClick.RemoveListener(OnLoadClick);
        settingsButton.onClick.RemoveListener(OnSettingsClick);
        QuitButton.onClick.RemoveListener(OnQuit);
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

    void OnQuit()
    {
        GameManager.Instance.QuitGame();
    }
}
