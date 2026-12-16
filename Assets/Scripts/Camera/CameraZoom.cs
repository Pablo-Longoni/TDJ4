using Unity.Cinemachine;
using UnityEngine;

public class CameraZoom : MonoBehaviour
{
    public float _maxZoom = 20;
    public float _minZoom = 5;
    public float _zoomSpeed = 5;
    public float _zoomSmoothness = 1;

    private float _currentZoom;

    public CinemachineCamera _cinemachineCamera;

    private PlayerInputReader _input;
    private void Awake()
    {
        _currentZoom = _cinemachineCamera.Lens.OrthographicSize;
        _input = FindFirstObjectByType<PlayerInputReader>();
    }

    private void Start()
    {
        _zoomSpeed = PlayerPrefs.GetFloat("ZoomSpeed", 160);
    }

    void Update()
    {
        if (_input == null) return;

        
        bool zoomAllowed = InputPermissions.IsAllowed(GameInput.Zoom);

        bool zoomIn = zoomAllowed && (_input.ZoomInHeld || Input.mouseScrollDelta.y > 0f);
        bool zoomOut = zoomAllowed && (_input.ZoomOutHeld || Input.mouseScrollDelta.y < 0f);

        if (zoomIn)
        {
            _currentZoom -= _zoomSpeed * Time.deltaTime;
        }

        if (zoomOut)
        {
            _currentZoom += _zoomSpeed * Time.deltaTime;
        }

        _currentZoom = Mathf.Clamp(_currentZoom, _minZoom, _maxZoom);

        _cinemachineCamera.Lens.OrthographicSize = Mathf.Lerp(
            _cinemachineCamera.Lens.OrthographicSize,
            _currentZoom,
            _zoomSmoothness * Time.deltaTime
        );
    }

    public void SetZoomSpeed(float newSpeed)
    {
        _zoomSpeed = newSpeed;
    }
}