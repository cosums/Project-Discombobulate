using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class VolumeScript : MonoBehaviour
{
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private TMP_InputField volumeInputField;
    [SerializeField] private AudioSource audioSFXObject;

    private AudioSource sfxAudioSource;
    private const string VolPrefKey = "MasterVol";

    void Start()
    {
        if (audioSFXObject == null || volumeSlider == null)
        {
            Debug.LogWarning("VolumeScript is missing a Slider or AudioSFXObject reference.", this);
            return;
        }

        // Grab the AudioSource from your AudioSFXObject
        sfxAudioSource = audioSFXObject.GetComponent<AudioSource>();
        if (sfxAudioSource == null)
        {
            Debug.LogWarning("No AudioSource component found on AudioSFXObject.", this);
            return;
        }

        // Load saved volume (default to 1.0 = full volume)
        float savedVolume = PlayerPrefs.GetFloat(VolPrefKey, 1f);
        volumeSlider.value = savedVolume;
        SetVolume(savedVolume);

        // Listen for slider and input field changes
        volumeSlider.onValueChanged.AddListener(SetVolume);

        if (volumeInputField != null)
        {
            volumeInputField.text = volumeSlider.value.ToString("F2");
            volumeInputField.onEndEdit.AddListener(OnInputEndEdit);
        }
    }

    public void SetVolume(float value)
    {
        float clampedValue = Mathf.Clamp(value, volumeSlider.minValue, volumeSlider.maxValue);

        if (sfxAudioSource != null)
        {
            sfxAudioSource.volume = clampedValue;
        }

        if (volumeInputField != null)
        {
            volumeInputField.text = clampedValue.ToString("F2");
        }

        PlayerPrefs.SetFloat(VolPrefKey, clampedValue);
    }

    private void OnInputEndEdit(string input)
    {
        if (float.TryParse(input, out float parsedValue))
        {
            float clampedValue = Mathf.Clamp(parsedValue, volumeSlider.minValue, volumeSlider.maxValue);
            volumeSlider.value = clampedValue; // Triggers SetVolume automatically
        }
        else if (volumeInputField != null)
        {
            volumeInputField.text = volumeSlider.value.ToString("F2");
        }
    }

    private void OnDisable()
    {
        PlayerPrefs.Save();
    }

    private void OnDestroy()
    {
        if (volumeSlider != null)
        {
            volumeSlider.onValueChanged.RemoveListener(SetVolume);
        }

        if (volumeInputField != null)
        {
            volumeInputField.onEndEdit.RemoveListener(OnInputEndEdit);
        }
    }
}
