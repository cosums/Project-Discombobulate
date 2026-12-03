using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class dummyswitchtogame : MonoBehaviour
{
    private Button _button;

    private void Awake()
    {
        // Grab the Button component attached to this same GameObject
        _button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        // Subscribe to the click event
        _button.onClick.AddListener(HandleButtonClick);
    }

    private void OnDisable()
    {
        // Unsubscribe to prevent memory leaks
        _button.onClick.RemoveListener(HandleButtonClick);
    }

    private void HandleButtonClick()
    {
        GameManager.Instance.StartGame();
    }
}
