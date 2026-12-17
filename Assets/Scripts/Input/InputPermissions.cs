using System;
using UnityEngine;

[Flags]
public enum GameInput
{
    None         = 0,
    Move         = 1 << 0,  
    Grab         = 1 << 1,  
    CameraFlip   = 1 << 2,  
    CameraRotate = 1 << 3,  
    Zoom         = 1 << 4,
    CameraHelp   = 1 << 5,
    Dash         = 1 << 6,
    All          = ~0
}

public static class InputPermissions
{
    public static GameInput Allowed { get; private set; } = GameInput.All;

    public static event Action<GameInput> Used;
    public static event Action Changed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnLoad()
    {
        Allowed = GameInput.All;
        Used = null;
        Changed = null;
    }

    public static bool IsAllowed(GameInput input) => (Allowed & input) != 0;

    public static void Set(GameInput allowed)
    {
        Allowed = allowed;
        Changed?.Invoke();
    }

    public static void Allow(GameInput input) => Set(Allowed | input);
    public static void Block(GameInput input) => Set(Allowed & ~input);
    public static void Reset() => Set(GameInput.All);

    public static void NotifyUsed(GameInput input) => Used?.Invoke(input);
}