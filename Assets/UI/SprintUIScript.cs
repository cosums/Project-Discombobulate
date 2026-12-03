using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class SprintUIScript : MonoBehaviour
{
    [SerializeField] 
    private PlayerController playerController;
    [SerializeField]
    private TMP_Text sprintText;
    [SerializeField]
    private Image walkIcon;
    [SerializeField]
    private Image runIcon;

    // Update is called once per frame
    void Update()
    {
        bool isSprinting = playerController.getIsSprinting();
        //sprintText.text = isSprinting ? "Sprinting" : "Walking";
        walkIcon.enabled = !isSprinting;
        runIcon.enabled = isSprinting;
    }
}
