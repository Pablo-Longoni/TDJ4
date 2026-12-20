using UnityEngine;
using Unity.Cinemachine;
public class LookAtMirror : Interactable
{
    private bool _isLooking;
    [SerializeField] private CinemachineCamera _isometricCamera;
    [SerializeField] private CinemachineCamera _mirrorCamera;
    [SerializeField] private PlayerMovement _playerMovement;
    protected override void Awake()
    {
        base.Awake();
    }

    private void LookMirror()
    {
        if (_isLooking)
        {
        //    _playerMovement._movementBlocked = true;
            _isometricCamera.Priority = 2;
            _mirrorCamera.Priority = 3;
        }
        else
        {
      //      _playerMovement._movementBlocked = false;
            _isometricCamera.Priority = 3;
            _mirrorCamera.Priority = 0;
        }
    }

    public override void Interact()
    {
        _isLooking = !_isLooking;

        LookMirror();

        HideInteractionIcon();
        Debug.Log("Looking at mirror: " + _isLooking);
    }
}

