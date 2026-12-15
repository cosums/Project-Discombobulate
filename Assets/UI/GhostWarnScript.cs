using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class GhostWarnScript : MonoBehaviour
{
    [SerializeField] 
    private Transform ghost;
    [SerializeField]
    private TMP_Text warnText;
    [SerializeField]
    private Transform player;

    public float warnDistance = 10f;


    // Update is called once per frame
    void Update()
    {
        if (player != null && ghost != null)
        {
            float distance = Vector3.Distance(player.position, ghost.position);
            Debug.Log("Distance to other object: " + distance);
            if(distance < warnDistance) {
                warnText.enabled = true;
            } else {
                warnText.enabled = false;
            }
        } else {
            warnText.enabled = false;
        }
    }
}
