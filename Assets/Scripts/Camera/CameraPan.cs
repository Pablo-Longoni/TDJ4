using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

// Poner este script en el objeto Cameras.
public class CameraPan : MonoBehaviour
{
    [SerializeField] private CameraChange _cameraChange;
    [SerializeField] private CinemachineCameraOffset _cameraOffset; // en la Isometric Camera

    [Header("Desplazamiento vertical")]
    [SerializeField] private float mouseSensitivity = 0.3f;
    [SerializeField] private float stickSpeed = 8f;
    [SerializeField] private float maxOffset = 60f;
    [SerializeField] private float returnSpeed = 10f;

    private InputAction _panAction;
    private float _offsetY;

    public bool IsPanning => _cameraChange._isIsometric && _panAction.IsPressed();

    private void Awake()
    {
        _panAction = new InputAction("CameraPan", InputActionType.Button);
        _panAction.AddBinding("<Gamepad>/buttonNorth");
        _panAction.AddBinding("<Mouse>/rightButton");
    }

    private void OnEnable() => _panAction.Enable();
    private void OnDisable() => _panAction.Disable();
    private void OnDestroy() => _panAction.Dispose();

    private void Update()
    {
        if (IsPanning)
        {
            // Mando: stick izquierdo
            if (Gamepad.current != null)
                _offsetY += Gamepad.current.leftStick.y.ReadValue() * stickSpeed * Time.deltaTime;

            // Ratón: arrastrar con clic derecho
            if (Input.GetMouseButton(1))
                _offsetY -= Input.GetAxis("Mouse Y") * mouseSensitivity;

            _offsetY = Mathf.Clamp(_offsetY, -maxOffset, maxOffset);
        }
        else if (!_cameraChange._isIsometric)
        {
            _offsetY = Mathf.MoveTowards(_offsetY, 0f, returnSpeed * Time.deltaTime);
        }

        _cameraOffset.Offset = new Vector3(0f, _offsetY, 0f);
    }

    public void ResetPan()
    {
        _offsetY = 0f;
    }
}