using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerInputReader : MonoBehaviour
{
    private PlayerControls _controls;

    
    private Vector2 _moveRaw;
    private bool _grabRaw;
    private Vector2 _lookRaw;
    private bool _rotateCameraRaw;
    private Vector2 _mouseDeltaRaw;
    private bool _zoomInRaw;
    private bool _zoomOutRaw;

    // Filtrados por permisos
    public Vector2 MoveInput => InputPermissions.IsAllowed(GameInput.Move) ? _moveRaw : Vector2.zero;
    public bool GrabPressed => InputPermissions.IsAllowed(GameInput.Grab) && _grabRaw;

    public Vector2 LookInput => InputPermissions.IsAllowed(GameInput.CameraRotate) ? _lookRaw : Vector2.zero;
    public bool RotateCameraPressed => InputPermissions.IsAllowed(GameInput.CameraRotate) && _rotateCameraRaw;
    public Vector2 MouseDelta => InputPermissions.IsAllowed(GameInput.CameraRotate) ? _mouseDeltaRaw : Vector2.zero;

    public bool ZoomInHeld => InputPermissions.IsAllowed(GameInput.Zoom) && _zoomInRaw;
    public bool ZoomOutHeld => InputPermissions.IsAllowed(GameInput.Zoom) && _zoomOutRaw;

    
    public bool CameraHelpPressed { get; private set; }
    public bool CameraFlipTriggered { get; private set; }
    public bool DashTriggered { get; private set; }

    // UI: nunca se bloquea
    public bool MenuTogglePressed { get; private set; }
    public Vector2 NavigateInput { get; private set; }

    public bool RestartKeyPressed { get; private set; }

    private float _restartHoldTime = 3f;
    private float _buttonBPressStart = -1f;

    private void Awake()
    {
        _controls = new PlayerControls();

        _controls.Gameplay.Move.performed += ctx =>
        {
            if (ChangeScene.IsPaused) return;
            _moveRaw = ctx.ReadValue<Vector2>();
        };
        _controls.Gameplay.Move.canceled += _ => _moveRaw = Vector2.zero;

        _controls.Player.Grab.performed += _ =>
        {
            if (ChangeScene.IsPaused) return;
            _grabRaw = true;
        };
        _controls.Player.Grab.canceled += _ => _grabRaw = false;

        _controls.Camera.RotateCamera.performed += _ =>
        {
            if (ChangeScene.IsPaused) return;
            _rotateCameraRaw = true;
        };
        _controls.Camera.RotateCamera.canceled += _ => _rotateCameraRaw = false;

        
        _controls.Camera.MouseDelta.performed += ctx =>
        {
            if (ChangeScene.IsPaused) return;
            _mouseDeltaRaw = ctx.ReadValue<Vector2>();

            if (_rotateCameraRaw
                && InputPermissions.IsAllowed(GameInput.CameraRotate)
                && _mouseDeltaRaw.sqrMagnitude > 1f)
            {
                InputPermissions.NotifyUsed(GameInput.CameraRotate);
            }
        };
        _controls.Camera.MouseDelta.canceled += _ => _mouseDeltaRaw = Vector2.zero;

        _controls.Camera.CameraHelp.performed += _ =>
        {
            if (ChangeScene.IsPaused) return;
            if (!InputPermissions.IsAllowed(GameInput.CameraHelp)) return;
            CameraHelpPressed = true;
        };
        _controls.Camera.CameraHelp.canceled += _ => CameraHelpPressed = false;

        _controls.Camera.CameraFlip.performed += _ =>
        {
            if (ChangeScene.IsPaused) return;
            if (!InputPermissions.IsAllowed(GameInput.CameraFlip)) return;
            CameraFlipTriggered = true;
            
        };

        _controls.Camera.ZoomIn.performed += _ =>
        {
            if (ChangeScene.IsPaused) return;
            _zoomInRaw = true;
        };
        _controls.Camera.ZoomIn.canceled += _ => _zoomInRaw = false;

        _controls.Camera.ZoomOut.performed += _ =>
        {
            if (ChangeScene.IsPaused) return;
            _zoomOutRaw = true;
        };
        _controls.Camera.ZoomOut.canceled += _ => _zoomOutRaw = false;

        
        _controls.UI.MenuOpenClose.performed += _ => MenuTogglePressed = true;
        _controls.UI.MenuOpenClose.canceled += _ => MenuTogglePressed = false;

        _controls.UI.Navigate.performed += ctx => NavigateInput = ctx.ReadValue<Vector2>();
        _controls.UI.Navigate.canceled += _ => NavigateInput = Vector2.zero;

        
        _controls.Camera.Look.performed += ctx =>
        {
            if (ChangeScene.IsPaused) return;
            _lookRaw = ctx.ReadValue<Vector2>();

            if (InputPermissions.IsAllowed(GameInput.CameraRotate) && _lookRaw.magnitude > 0.3f)
            {
                InputPermissions.NotifyUsed(GameInput.CameraRotate);
            }
        };
        _controls.Camera.Look.canceled += _ => _lookRaw = Vector2.zero;

        _controls.Player.Dash.performed += _ =>
        {
            if (ChangeScene.IsPaused) return;
            if (!InputPermissions.IsAllowed(GameInput.Dash)) return;
            DashTriggered = true;
            InputPermissions.NotifyUsed(GameInput.Dash);
        };
    }

    private void OnEnable()
    {
        _controls.Enable();
        _controls.Gameplay.Enable();
        _controls.Camera.Enable();
        _controls.UI.Enable();
    }

    private void OnDisable()
    {
        _controls.Disable();
    }

    private void Update()
    {
        if (ChangeScene.IsPaused) return;

        if (Gamepad.current != null)
        {
            if (Gamepad.current.buttonEast.wasPressedThisFrame)
            {
                _buttonBPressStart = Time.time;
            }

            if (Gamepad.current.buttonEast.wasReleasedThisFrame)
            {
                _buttonBPressStart = -1f;
            }

            if (_buttonBPressStart > 0f && Gamepad.current.buttonEast.isPressed)
            {
                if (Time.time - _buttonBPressStart >= _restartHoldTime)
                {
                    RestartLevel();
                    _buttonBPressStart = -1f;
                }
            }
        }
    }

    private void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    
    public void ConsumeDash()
    {
        DashTriggered = false;
    }

    public void ResetFlags()
    {
        CameraFlipTriggered = false;
        CameraHelpPressed = false;
        MenuTogglePressed = false;
        
        DashTriggered = false;
    }
}