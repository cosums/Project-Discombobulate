using TMPro;
using UnityEngine;

public class InteractTextUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI tmp;

    public static InteractTextUI Instance;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
    }

    public void SetText(string text)
    {
        tmp.text = text;
    }

    public void HideText()
    {
        tmp.text = "";
    }
}
