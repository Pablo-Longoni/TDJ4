using TMPro;
using UnityEngine;

/// <summary>
/// Ponlo en un objeto que tenga un TextMeshPro (UI o 3D).
/// Muestra un texto si juegas con teclado/mouse y otro si juegas con mando,
/// y cambia solo cuando el jugador cambia de dispositivo.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(TMP_Text))]
public class InputPromptText : MonoBehaviour
{
    [Header("Textos")]
    [TextArea(1, 3)]
    [SerializeField] private string _keyboardMouseText = "Usa W A S D para moverte";

    [TextArea(1, 3)]
    [SerializeField] private string _gamepadText = "Usa el stick izquierdo para moverte";

    [Header("Opcional")]
    [Tooltip("Si lo dejas vacío, el mando de PlayStation usa el texto de mando de arriba. " +
             "Útil cuando el nombre de los botones cambia (A/Cruz, X/Cuadrado...).")]
    [TextArea(1, 3)]
    [SerializeField] private string _playStationText = "";

    private TMP_Text _label;

    private void Awake()
    {
        _label = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        InputDeviceDetector.SchemeChanged += Refresh;
        Refresh(InputDeviceDetector.Current);
    }

    private void OnDisable()
    {
        InputDeviceDetector.SchemeChanged -= Refresh;
    }

    private void Refresh(InputScheme scheme)
    {
        if (_label == null) return;

        switch (scheme)
        {
            case InputScheme.PlayStation:
                _label.text = string.IsNullOrEmpty(_playStationText) ? _gamepadText : _playStationText;
                break;

            case InputScheme.Xbox:
                _label.text = _gamepadText;
                break;

            default:
                _label.text = _keyboardMouseText;
                break;
        }
    }

    // Para cambiar los textos desde otro script (por ejemplo, al avanzar un paso del tutorial)
    public void SetTexts(string keyboardMouse, string gamepad, string playStation = "")
    {
        _keyboardMouseText = keyboardMouse;
        _gamepadText = gamepad;
        _playStationText = playStation;
        Refresh(InputDeviceDetector.Current);
    }
}