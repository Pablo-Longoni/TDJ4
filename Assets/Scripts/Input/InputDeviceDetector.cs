using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.Utilities;

public enum InputScheme
{
    KeyboardMouse,
    Xbox,
    PlayStation
}

/// <summary>
/// Detecta si el jugador está usando teclado/mouse o mando (y de qué tipo).
/// Se crea solo al iniciar el juego: no hay que ponerlo en ninguna escena.
/// Uso desde otros scripts: InputDeviceDetector.Current y el evento InputDeviceDetector.SchemeChanged.
/// </summary>
public class InputDeviceDetector : MonoBehaviour
{
    // Para que un stick con "drift" no cambie los iconos sin querer
    private const float StickThreshold = 0.5f;

    public static InputScheme Current { get; private set; } = InputScheme.KeyboardMouse;
    public static event Action<InputScheme> SchemeChanged;

    private IDisposable _buttonListener;

    // Evita estado "pegado" si tienes desactivado el Domain Reload en el editor
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Current = InputScheme.KeyboardMouse;
        SchemeChanged = null;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        GameObject go = new GameObject("InputDeviceDetector");
        DontDestroyOnLoad(go);
        go.AddComponent<InputDeviceDetector>();
    }

    private void OnEnable()
    {
        // Cualquier botón de teclado, mouse o mando
        _buttonListener = InputSystem.onAnyButtonPress.Call(OnAnyButtonPressed);
    }

    private void OnDisable()
    {
        _buttonListener?.Dispose();
        _buttonListener = null;
    }

    private void Update()
    {
        // Los sticks no cuentan como "botón", así que se revisan aparte
        // (necesario para jugar solo con el stick izquierdo, como en el nivel 1)
        Gamepad pad = Gamepad.current;
        if (pad == null) return;

        float limit = StickThreshold * StickThreshold;
        if (pad.leftStick.ReadValue().sqrMagnitude > limit ||
            pad.rightStick.ReadValue().sqrMagnitude > limit)
        {
            Apply(pad);
        }
    }

    private void OnAnyButtonPressed(InputControl control)
    {
        Apply(control.device);
    }

    // Para forzar un esquema a mano (opciones del juego, pruebas, etc.)
    public static void ForceScheme(InputScheme scheme)
    {
        if (scheme == Current) return;
        Current = scheme;
        SchemeChanged?.Invoke(Current);
    }

    private static void Apply(InputDevice device)
    {
        if (!TryGetScheme(device, out InputScheme scheme)) return;
        ForceScheme(scheme);
    }

    private static bool TryGetScheme(InputDevice device, out InputScheme scheme)
    {
        scheme = Current;

        if (device is Keyboard || device is Mouse)
        {
            scheme = InputScheme.KeyboardMouse;
            return true;
        }

        if (device is Gamepad)
        {
            scheme = IsPlayStation(device) ? InputScheme.PlayStation : InputScheme.Xbox;
            return true;
        }

        // Touch, pen, etc.: se ignoran
        return false;
    }

    private static bool IsPlayStation(InputDevice device)
    {
        if (device is DualShockGamepad) return true;

        string info = (device.description.product + " " +
                       device.description.manufacturer + " " +
                       device.displayName).ToLowerInvariant();

        return info.Contains("dualsense") || info.Contains("dualshock") ||
               info.Contains("playstation") || info.Contains("sony");
    }
}