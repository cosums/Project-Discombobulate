using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class dummyswitchtogame : MonoBehaviour
{
    [SerializeField] private string sceneNameToLoad;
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
        if (!string.IsNullOrEmpty(sceneNameToLoad))
        {
            SceneManager.LoadScene(sceneNameToLoad);
        }
        else
        {
            Debug.LogWarning("Scene name is empty on " + gameObject.name);
        }
    }
}
