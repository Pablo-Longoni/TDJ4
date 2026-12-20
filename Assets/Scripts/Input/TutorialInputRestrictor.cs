using UnityEngine;
using UnityEngine.Events;

public class TutorialInputRestrictor : MonoBehaviour
{
    private static TutorialInputRestrictor _active;

    [Header("Inputs permitidos al empezar el nivel")]
    [SerializeField] private GameInput _initialAllowed = GameInput.Move;

    [Header("Desbloqueo (opcional)")]
    [Tooltip("Cuando el jugador use este input, se desbloquea lo de abajo")]
    [SerializeField] private GameInput _completionInput = GameInput.None;
    [Tooltip("Se SUMA a los inputs ya permitidos")]
    [SerializeField] private GameInput _unlockAfter = GameInput.None;
    [SerializeField] private UnityEvent _onCompleted; 

    private bool _completed;

    private void Awake()
    {
        _active = this;
        InputPermissions.Set(_initialAllowed);
    }

    private void OnEnable()  => InputPermissions.Used += OnInputUsed;
    private void OnDisable() => InputPermissions.Used -= OnInputUsed;

    private void OnDestroy()
    {
        
        if (_active == this)
        {
            _active = null;
            InputPermissions.Reset();
        }
    }

    private void OnInputUsed(GameInput used)
    {
        if (_completed || _completionInput == GameInput.None) return;
        if ((used & _completionInput) == 0) return;

        _completed = true;
        InputPermissions.Allow(_unlockAfter);
        _onCompleted?.Invoke();
    }
}