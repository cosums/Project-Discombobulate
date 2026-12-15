using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FlashlightUIScript : MonoBehaviour
{
    [SerializeField] 
    private Light playerLight;
    [SerializeField]
    private TMP_Text lightText;

    // Update is called once per frame
    void Update()
    {
        lightText.text = playerLight.enabled ? "ON" : "OFF";
    }
}
