using UnityEngine;

public class GhostlyCurtainController : MonoBehaviour
{
    [SerializeField] private GameObject openCurtainRoot;
    [SerializeField] private GameObject closedCurtainRoot;
    private Collider col;
    [SerializeField] private string stageToUnlockAt;
    [SerializeField] private GameObject vfx;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        col = GetComponent<Collider>();
        if (col == null) Debug.LogWarning("a ghostly curtain cant find its collider");
        if (openCurtainRoot == null) Debug.LogWarning("a ghostly curtain cant find its open root");
        if (closedCurtainRoot == null) Debug.LogWarning("a ghostly curtain cant find its closed root");
        if (vfx == null) Debug.LogWarning("a ghostly curtain cant find its vfx");

        ProgressManager pm = ProgressManager.Instance;
        pm.OnStageChanged += (string prev, string next) =>
        {
            if (next == stageToUnlockAt)
            {
                AllowOpening();
            }
        };
    }

    void AllowOpening()
    {
        if (vfx) vfx.SetActive(false);
        if(openCurtainRoot) openCurtainRoot.SetActive(true);
        if(closedCurtainRoot) closedCurtainRoot.SetActive(false);
        if(col) col.enabled = false;
    }
}
