using System;
using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState { 
    MainMenu = 0, 
    Playing = 1, 
    Paused = 2,
    Therapy = 3,
    Dying = 4
}

public class GameManager : MonoBehaviour
{
    public bool RanFirstLoad = false;

    public static GameManager Instance;
    public GameState CurrentState { get; private set; }
    
    public static event Action<GameState> OnStateExited;
    public static event Action<GameState> OnStateEntered;

    [SerializeField] private string m_StartScene;
    [SerializeField] private string m_LevelScene;
    [SerializeField] private SceneFader m_SceneFader;

    public void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // for debug purposes!
            if (SceneManager.GetActiveScene().name == m_LevelScene)
            {
                ChangeState(GameState.Playing);
            } else {
                ChangeState(GameState.MainMenu);
            }

        } else
        {
            Debug.LogWarning(">1 Game Manager in scene!");
            Destroy(gameObject);
        }
    }

    public void OnEnable() 
    {
        SummonManager.OnSummonStart += HandleSummoning;
    }

    public void OnDisable()
    {
        SummonManager.OnSummonStart -= HandleSummoning;
    }

    public void ChangeState(GameState state)
    {
        Debug.Log("[GameManager]: Changing state to " + state);
        
        ExitState(CurrentState);
        OnStateExited?.Invoke(CurrentState);

        CurrentState = state;

        EnterState(state);
        OnStateEntered?.Invoke(state);
    }

    public void RestoreSave()
    {
        SaltMaster.allowedToPlaceSalt = LoreItemManager.Instance.IsCurrentGroupComplete;
        m_SceneFader.FadeToScene(m_LevelScene);
        ChangeState(GameState.Playing);
    }

    public void StartGame()
    {
        m_SceneFader.FadeToScene(m_LevelScene);
        ChangeState(GameState.Playing);
    }

    private void ExitState(GameState state)
    {
        switch (state)
        {
            case GameState.Playing:
                break;
            case GameState.Paused:
                break;
            case GameState.Therapy:
                break;
            case GameState.Dying:
                break;
        }
    }

    private void EnterState(GameState state)
    {
        switch (state)
        {
            case GameState.MainMenu:
                Time.timeScale = 1;
                UIManager.EnableCursor();
                break;
            case GameState.Playing:
                Time.timeScale = 1;
                UIManager.DisableCursor();
                break;
            case GameState.Paused:
                Time.timeScale = 0;
                UIManager.EnableCursor();
                break;
            case GameState.Therapy:
                Time.timeScale = 1;
                UIManager.EnableCursor();
                break;
            case GameState.Dying:
                Time.timeScale = 1;
                UIManager.DisableCursor();
                break;
        }
    }

    private void HandleSummoning()
    {
        ChangeState(GameState.Therapy);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void ReturnToTitle()
    {
        m_SceneFader.FadeToScene(m_StartScene);
        ChangeState(GameState.MainMenu);
        
    }
}
