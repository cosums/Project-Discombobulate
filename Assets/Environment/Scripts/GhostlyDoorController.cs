using UnityEngine;

public class GhostlyDoorController : MonoBehaviour
{
    // TODO refactor to list of doorControllers for double door
    private DoorController doorController;
    [SerializeField] private string stageToUnlockAt;
    [SerializeField] private GameObject vfx;
    private bool canOpen = false;
    private bool hasOpenedOnce = false;
    private static bool hasTriedOpeningOnce = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        doorController = GetComponent<DoorController>();
        if (doorController != null)
        {
            doorController.OnTryOpenDoor += OnTryOpenDoor;
            doorController.Lock(true);
        }
        else
        {
            Debug.LogWarning("a ghostly door cant find door controller");
        }
        if (vfx == null) Debug.LogWarning("a ghostly door cant find its vfx");

        ProgressManager pm = ProgressManager.Instance;
        pm.OnStageChanged += (string prev, string next) =>
        {
            if (next == stageToUnlockAt)
            {
                AllowOpening();
            }
        };
    }

    private void Update()
    {
        if(doorController && !hasOpenedOnce) doorController.KeepDoorShut();
    }

    void AllowOpening()
    {
        if (vfx) vfx.SetActive(false);
        canOpen = true;
        doorController.LeaveDoorAjar();
        doorController.OpenDoor(false);
    }

    void OnTryOpenDoor()
    {
        if (!hasTriedOpeningOnce && !canOpen)
        {
            Debug.Log("== called OnTryOpenDoor, couldn't open");
            // TODO play some dialogue
        }
        if (!hasOpenedOnce && canOpen)
        {
            Debug.Log("== called OnTryOpenDoor, canOpen");
            OnFirstOpen();
        }
    }

    void OnFirstOpen()
    {
        Debug.Log("== called OnFirstOpen");
        hasOpenedOnce = true;
        doorController.Lock(false);
        doorController.OpenDoor(true);
    }
}
