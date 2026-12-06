using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class CameraRotation : MonoBehaviour
{
    [Header("Rotation settings")]
    public float _rotationSpeed = 360f;

    [Header("Mobile rotation")]
    [SerializeField] private float _mobileRotationMultiplier = 0.25f;

    [SerializeField] private CameraChange _cameraChange;
    [SerializeField] private PlayerInputReader _inputReader;

    [Header("Tutorial drag")]
    [SerializeField] private TMP_Text dragTutorial;
    [SerializeField] private float tutorialDuration = 2f;

    private bool rotationDetected = false;

    private void Awake()
    {
        _inputReader = FindFirstObjectByType<PlayerInputReader>();
    }

    private void Start()
    {
        _rotationSpeed = PlayerPrefs.GetFloat("RotationSpeed", 360);

        if (dragTutorial != null)
        {
            dragTutorial.gameObject.SetActive(true);
        }
    }

    void Update()
    {
        if (!_cameraChange._isIsometric)
            return;

        bool isRotating = false;

#if UNITY_EDITOR || UNITY_STANDALONE
        // Mouse (solo PC/Editor): en Android el toque simula el mouse
        // y haría rotar la cámara al usar el joystick de movimiento.
        if (Input.GetMouseButton(0) &&
            (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject()))
        {
            float mouseX = Input.GetAxis("Mouse X");

            if (Mathf.Abs(mouseX) > 0.01f)
            {
                isRotating = true;

                transform.Rotate(
                    Vector3.up,
                    mouseX * _rotationSpeed * Time.deltaTime
                );
            }
        }
#endif

        // Gamepad - Rotación izquierda
        if (Input.GetButton("RotateLeft"))
        {
            isRotating = true;

            transform.Rotate(
                Vector3.up,
                -_rotationSpeed * Time.deltaTime
            );
        }

        // Gamepad - Rotación derecha
        if (Input.GetButton("RotateRight"))
        {
            isRotating = true;

            transform.Rotate(
                Vector3.up,
                _rotationSpeed * Time.deltaTime
            );
        }

        // Joystick (Look)
        Vector2 look = _inputReader.LookInput;

        if (Mathf.Abs(look.x) > 0.1f)
        {
            isRotating = true;

            transform.Rotate(
                Vector3.up,
                look.x * _rotationSpeed * _mobileRotationMultiplier * Time.deltaTime
            );
        }

        if (isRotating && !rotationDetected)
        {
            rotationDetected = true;

            StartCoroutine(HideDragTutorial());
        }
    }

    private IEnumerator HideDragTutorial()
    {
        yield return new WaitForSeconds(tutorialDuration);

        if (dragTutorial != null)
        {
            dragTutorial.gameObject.SetActive(false);
        }
    }

    public void ResetRotation()
    {
        transform.rotation = Quaternion.Euler(0, 0, 0);
    }

    public void SetRotationSpeed(float newSpeed)
    {
        _rotationSpeed = newSpeed;
    }
}