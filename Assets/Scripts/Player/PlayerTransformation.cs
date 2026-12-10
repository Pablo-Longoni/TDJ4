
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class PlayerTransformation : MonoBehaviour
{
    [Header("Flip settings")]
    public int _totalAmountOfFlips;
    public int _currentTrans = 0;

    [SerializeField] private int _transformUpgrade = 1;

    public CameraChange _cameraChange;
    public TextMeshProUGUI _textTrans;

    [Header("Feedback visual")]
    public Color _threeStarColor = Color.white;
    public Color _twoStarColor = Color.yellow;
    public Color _oneStarColor = Color.red;
    public float _pulseScale = 1.3f;
    public float _pulseDuration = 0.2f;

    [Header("Feedback sonoro")]
    [SerializeField] private AudioSource _audioSource;

    [SerializeField] public Button _cheatButton;
    private bool _cheatOn = false;

    private bool _isBlinking = false;
    private bool _isPulsing = false;

    private PlayerControls _inputActions;

    private void Awake()
    {
        _inputActions = new PlayerControls();
    }

    private void OnEnable()
    {
        _inputActions.Camera.Enable();
        _inputActions.Camera.CameraFlip.performed += OnCameraFlipPressed;
    }

    private void OnDisable()
    {
        _inputActions.Camera.CameraFlip.performed -= OnCameraFlipPressed;
        _inputActions.Camera.Disable();
    }

    private void Start()
    {
        _currentTrans = 0;
        UpdateTransText();
    }

    private void OnCameraFlipPressed(InputAction.CallbackContext context)
    {
        if (ChangeScene.IsPaused) return;

        // Ahora siempre se puede cambiar de cámara.
        _cameraChange._canChange = true;
    }

    // Ya no existe un límite de rotaciones.
    public bool CanTransform()
    {
        return true;
    }

    // Se llama cuando el jugador realiza una rotación válida.
    public void PlayerTransformed()
    {
        _currentTrans++;

        UpdateTransText();
    }

    private void UpdateTransText()
    {
        _textTrans.text = "Flips: " + _currentTrans;
        
        float flipPercentage = (float)_currentTrans / _totalAmountOfFlips;

        if (flipPercentage <= 1f)
        {
            _textTrans.color = _threeStarColor;
        }
        else if (flipPercentage <= 1.5f)
        {
            _textTrans.color = _twoStarColor;
        }
        else 
        {
            _textTrans.color = _oneStarColor;
        }

        if (_totalAmountOfFlips <= 0)
        {
            _textTrans.color = _threeStarColor;
        }
    }

    public void CheatTransformation()
    {
        _cheatOn = !_cheatOn;

        if (_cheatOn)
        {
            _totalAmountOfFlips = 1000;
        }

        UpdateTransText();
    }

    public void TransformUpgrade()
    {
        _totalAmountOfFlips += _transformUpgrade;

        UpdateTransText();

        if (!_isBlinking)
            StartCoroutine(BlinkText());
    }

    IEnumerator BlinkText()
    {
        _isBlinking = true;

        for (int i = 0; i < 4; i++)
        {
            _textTrans.enabled = false;
            yield return new WaitForSeconds(0.15f);

            _textTrans.enabled = true;
            yield return new WaitForSeconds(0.15f);
        }

        _isBlinking = false;
    }

    IEnumerator PulseText()
    {
        _isPulsing = true;

        Vector3 originalScale = _textTrans.transform.localScale;
        Vector3 targetScale = originalScale * _pulseScale;

        float t = 0f;

        while (t < _pulseDuration)
        {
            t += Time.deltaTime;

            _textTrans.transform.localScale =
                Vector3.Lerp(originalScale, targetScale, t / _pulseDuration);

            yield return null;
        }

        t = 0f;

        while (t < _pulseDuration)
        {
            t += Time.deltaTime;

            _textTrans.transform.localScale =
                Vector3.Lerp(targetScale, originalScale, t / _pulseDuration);

            yield return null;
        }

        _textTrans.transform.localScale = originalScale;
        _isPulsing = false;
    }
}
