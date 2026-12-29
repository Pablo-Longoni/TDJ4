using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;


public class CameraPan : MonoBehaviour
{
    [SerializeField] private CameraChange _cameraChange;
    [SerializeField] private CinemachineCameraOffset _cameraOffset; // en la Isometric Camera

    [Header("Desplazamiento vertical")]
    [SerializeField] private float mouseSensitivity = 0.3f;
    [SerializeField] private float stickSpeed = 8f;
    [SerializeField] private float stickDeadZone = 0.3f;
    [SerializeField] private float maxOffset = 5f;
    [SerializeField] private float returnSpeed = 10f;

    private InputAction _panAction;
    private bool _panMode;
    private float _offsetY;


    public bool IsPanning => _cameraChange._isIsometric && (_panMode || Input.GetMouseButton(1));

    private void Awake()
    {
        _panAction = new InputAction("CameraPan", InputActionType.Button, "<Gamepad>/buttonNorth");
    }

    private void OnEnable() => _panAction.Enable();
    private void OnDisable() => _panAction.Disable();
    private void OnDestroy() => _panAction.Dispose();

    private void Update()
    {
        if (_cameraChange._isIsometric)
        {

            if (_panAction.WasPressedThisFrame())
                _panMode = !_panMode;


            if (_panMode && Gamepad.current != null)
            {
                Vector2 stick = Gamepad.current.rightStick.ReadValue();
                if (Mathf.Abs(stick.y) > stickDeadZone)
                    _offsetY += stick.y * stickSpeed * Time.deltaTime;
            }


            if (Input.GetMouseButton(1))
                _offsetY -= Input.GetAxis("Mouse Y") * mouseSensitivity;

            _offsetY = Mathf.Clamp(_offsetY, -maxOffset, maxOffset);
        }
        else
        {
            _panMode = false;
            _offsetY = Mathf.MoveTowards(_offsetY, 0f, returnSpeed * Time.deltaTime);
        }

        _cameraOffset.Offset = new Vector3(0f, _offsetY, 0f);
    }

    public void ResetPan()
    {
        _panMode = false;
        _offsetY = 0f;
    }
}