using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

[RequireComponent(typeof(Button))]
public class FileItemUI : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button deleteButton;

    [Header("Labels")]
    [SerializeField] private TMP_Text saveNumText;
    [SerializeField] private TMP_Text chapterText;
    [SerializeField] private TMP_Text progressText;
    [SerializeField] private TMP_Text playtimeText;
    [SerializeField] private TMP_Text lastPlayedText;

    private Button selectButton;

    private void Awake()
    {
        selectButton = GetComponent<Button>();
        selectButton.onClick.AddListener(OnSelectClicked);

        if (deleteButton != null)
        {
            deleteButton.onClick.AddListener(OnDeleteClicked);
        }
    }

    public void Setup(SaveData data, int slotIndex)
    {
        if (saveNumText != null)
        {
            saveNumText.text = $"File {slotIndex + 1}";
        }

        if (progressText != null)
        {
            int progressPercent = CalculateProgress(data);
            progressText.text = $"Progress: {progressPercent}%";
        }

        if (playtimeText != null)
        {
            playtimeText.text = FormatTime(data.Playtime);
        }
    }

    private void OnSelectClicked()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartGame();
        }
    }

    private void OnDeleteClicked()
    {
        // Delete save logic here
        gameObject.SetActive(false);
    }

    private string FormatTime(float seconds)
    {
        TimeSpan t = TimeSpan.FromSeconds(seconds);
        return $"Total Playtime: {(int)t.TotalHours}h {t.Minutes}m";
    }

    private int CalculateProgress(SaveData data)
    {
        bool[] flags = new bool[]
        {
            // Key flags (5)
            data.HasLibraryKey,
            data.HasOfficeKey,
            data.HasMasterBedroomKey,
            data.HasMalloryBedroomKey,
            data.HasSecretRoomKey,

            // Item flags (12)
            data.HasMotherDeadNotice,
            data.HasFatherJournal,
            data.Has1873Newspaper,
            data.HasRosethroneLedger,
            data.HasLondonLetter,
            data.HasMallorysJournal,
            data.HasTrainTicket,
            data.HasPackedTrunk,
            data.HasNewspaperDeaths,
            data.HasMurderWeapon,
            data.HasSuicideWeapon,
            data.HasFathersNote,

            // Journal entries (1)
            data.HasJournal1
        };

        int unlockedCount = 0;
        foreach (bool flag in flags)
        {
            if (flag) unlockedCount++;
        }

        float percentage = ((float)unlockedCount / flags.Length) * 100f;
        return Mathf.RoundToInt(percentage);
    }
}
