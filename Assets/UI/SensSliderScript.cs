using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SensSliderScript : MonoBehaviour
{
    [SerializeField] private Slider sensSlider;
    [SerializeField] private TMP_InputField sensInputField;
    [SerializeField] private PlayerController controller;

    private const string SensPrefKey = "MasterSens";

    void Start()
    {
        if (sensSlider == null)
        {
            Debug.LogWarning("SensSliderScript is missing a Slider or PlayerController reference.", this);
            return;
        }

        // Load saved volume (default to 1.0 = full volume)
        float savedSens = PlayerPrefs.GetFloat(SensPrefKey, 1f);
        sensSlider.value = savedSens;
        SetSens(savedSens);

        // Listen for slider and input field changes
        sensSlider.onValueChanged.AddListener(SetSens);

        if (sensInputField != null)
        {
            sensInputField.text = sensSlider.value.ToString("F2");
            sensInputField.onEndEdit.AddListener(OnInputEndEdit);
        }
    }

    public void SetSens(float value)
    {
        float clampedValue = Mathf.Clamp(value, sensSlider.minValue, sensSlider.maxValue);

        if (controller != null)
        {
            controller.MouseSensitivity = clampedValue;
        }

        if (sensInputField != null)
        {
            sensInputField.text = clampedValue.ToString("F2");
        }

        PlayerPrefs.SetFloat(SensPrefKey, clampedValue);
    }

    private void OnInputEndEdit(string input)
    {
        if (float.TryParse(input, out float parsedValue))
        {
            float clampedValue = Mathf.Clamp(parsedValue, sensSlider.minValue, sensSlider.maxValue);
            sensSlider.value = clampedValue; // Triggers SetVolume automatically
        }
        else if (sensInputField != null)
        {
            sensInputField.text = sensSlider.value.ToString("F2");
        }
    }

    private void OnDisable()
    {
        PlayerPrefs.Save();
    }

    private void OnDestroy()
    {
        if (sensSlider != null)
        {
            sensSlider.onValueChanged.RemoveListener(SetSens);
        }

        if (sensInputField != null)
        {
            sensInputField.onEndEdit.RemoveListener(OnInputEndEdit);
        }
    }
}
