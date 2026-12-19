using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class DoorController : MonoBehaviour, IInteractable
{
    // I adoor this script guys
    // reply to my code comments im so lonely
    // hi so lonely im dad
    
    [SerializeField] private Transform m_DoorPivot;
    [SerializeField] private Vector3 m_DoorOpenRotation;
    [SerializeField] private Vector3 m_DoorAjarRotation;
    [SerializeField] private float m_Speed;

    private static AudioClip _doorOpenClip;
    private static bool _attemptedDoorOpenClipLoad;

    private Vector3 _closeRotation = Vector3.zero;
    private float _progress = 0;
    private bool _open = false;
    private bool _done = false;
    private bool _ajar = false;
    private bool _locked = false;

    public Action OnTryOpenDoor = () => { };

    void Update()
    {
        Vector3 targetRot = _open ? m_DoorOpenRotation : (_ajar ? m_DoorAjarRotation : _closeRotation);
        Vector3 startRot = _open ? (_ajar ? m_DoorAjarRotation : _closeRotation) : m_DoorOpenRotation;
        _progress = 1f - Mathf.Exp(-m_Speed * Time.deltaTime) + _progress;
        _progress = Mathf.Min(1f, _progress);
        m_DoorPivot.localRotation = Quaternion.Lerp(Quaternion.Euler(startRot), Quaternion.Euler(targetRot), _progress);

        _done = targetRot == m_DoorPivot.localEulerAngles;
        if(_done && _open)
        {
            _ajar = false;
        }
        
    }

    public void OpenDoor(bool open)
    {
        if (open != _open)
        {
            PlayDoorOpenSound();
        }

        _open = open;
        _progress = 0;
    }

    private void PlayDoorOpenSound()
    {
        if (!_attemptedDoorOpenClipLoad)
        {
            _doorOpenClip = Resources.Load<AudioClip>("door_open");
            _attemptedDoorOpenClipLoad = true;
        }

        if (_doorOpenClip == null)
        {
            Debug.LogError("[DoorController] Could not load Resources/door_open.");
            return;
        }

        if (AudioManager.Instance == null)
        {
            Debug.LogError("[DoorController] Cannot play door_open because AudioManager is missing.");
            return;
        }

        AudioManager.Instance.PlayOneShot(_doorOpenClip, 1f, transform);
    }

    public void LeaveDoorAjar()
    {
        _ajar = true;
    }

    public void Lock(bool b)
    {
        _locked = b;
    }

    public void KeepDoorShut()
    {
        _open = false;
    }

    public void HoverEnter()
    {
        InteractTextUI.Instance.SetText("[E] " + "Open");

    }

    public void HoverExit()
    {
        InteractTextUI.Instance.HideText();
    }

    public void InteractEnter()
    {
        Debug.Log("Tried opening door!");
        if(!_locked) OpenDoor(!_open);
        OnTryOpenDoor();

        InteractTextUI.Instance.HideText();
    }
}
