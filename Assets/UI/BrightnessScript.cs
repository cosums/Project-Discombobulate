using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using TMPro;

public class BrightnessScript : MonoBehaviour
{
    [SerializeField] private Slider brightnessSlider;
    [SerializeField] private TMP_InputField brightnessInputField;
    [SerializeField] private Volume globalVolume;

    private ColorAdjustments colorAdjustments;
    private const string BrightnessPrefKey = "MasterBrightness";

    void Start()
    {
        if (globalVolume == null || brightnessSlider == null)
        {
            Debug.LogWarning("BrightnessScript is missing a Slider or Global Volume reference.", this);
            return;
        }

        if (globalVolume.profile.TryGet(out colorAdjustments))
        {
            float savedBrightness = PlayerPrefs.GetFloat(BrightnessPrefKey, 0f);
            brightnessSlider.value = savedBrightness;
            SetBrightness(savedBrightness);

            brightnessSlider.onValueChanged.AddListener(SetBrightness);
        }
        else
        {
            Debug.LogWarning("ColorAdjustments override not found on the assigned Volume Profile.", this);
        }

         // Set initial text to match the slider
        brightnessInputField.text = brightnessSlider.value.ToString("F2");

        // Listen for when the user finishes typing in the input field
        brightnessInputField.onEndEdit.AddListener(OnInputEndEdit);
    }

    public void SetBrightness(float value)
    {
        if (colorAdjustments != null)
        {
            colorAdjustments.postExposure.value = value;
            brightnessInputField.text = brightnessSlider.value.ToString("F2");
            PlayerPrefs.SetFloat(BrightnessPrefKey, value);
        }
    }

    private void OnInputEndEdit(string input)
    {
        // Convert the typed string into a float safely
        if (float.TryParse(input, out float parsedValue))
        {
            // Clamp the number so it stays within the slider's min/max limits
            float clampedValue = Mathf.Clamp(parsedValue, brightnessSlider.minValue, brightnessSlider.maxValue);
            
            // Updating the slider automatically triggers your BrightnessScript
            brightnessSlider.value = clampedValue;
            brightnessInputField.text = clampedValue.ToString("F2");
        }
        else
        {
            // Reset text to the current slider value if the user typed invalid characters
            brightnessInputField.text = brightnessSlider.value.ToString("F2");
        }
    }

    private void OnDisable()
    {
        // Save to disk once when closing the settings menu or disabling the object
        PlayerPrefs.Save();
    }

    private void OnDestroy()
    {
        if (brightnessSlider != null)
        {
            brightnessSlider.onValueChanged.RemoveListener(SetBrightness);
        }
    }
}
