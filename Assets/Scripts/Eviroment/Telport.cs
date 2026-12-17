using System.Collections;
using UnityEngine;

public class Telport : MonoBehaviour
{
    [SerializeField] public Transform _destination;
    [SerializeField] private float cooldownTime = 0.5f;
    [SerializeField] public PlayerGrab _playerGrab;
    [SerializeField] private float _moveSpeed = 3f;
    [SerializeField] public CubeAnimation _cubeAnimation;
    [SerializeField] public CameraShake _cameraShake;
    [SerializeField] public AudioManager _audioManager;

    private Collider _portalCollider;
    private bool _lastGrabbedState;

    private void Awake()
    {
        _portalCollider = GetComponent<Collider>();
    }

    private void Start()
    {
        ApplyState(_playerGrab.isGrabbed);
    }

    private void Update()
    {
        // Solo cambia el collider cuando el estado realmente cambia
        if (_playerGrab.isGrabbed != _lastGrabbedState)
        {
            ApplyState(_playerGrab.isGrabbed);
        }
    }

    // Con cubo = collider sólido (pared). Sin cubo = trigger (teletransporta).
    private void ApplyState(bool grabbed)
    {
        _lastGrabbedState = grabbed;
        _portalCollider.isTrigger = !grabbed;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || _playerGrab.isGrabbed) return;

        PlayerCooldown cooldown = other.GetComponent<PlayerCooldown>();
        if (cooldown != null && cooldown.canTeleport)
        {
            StartCoroutine(Teleport(other, cooldown));
            _cameraShake.Shake(0.5f, 0.5f, 0.5f);
        }
    }

    private IEnumerator Teleport(Collider other, PlayerCooldown cooldown)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.soundSource.PlayOneShot(AudioManager.Instance._teleportPlayer);
        }

        cooldown.canTeleport = false;
        other.transform.position = _destination.position;
        yield return new WaitForSeconds(cooldownTime);
        cooldown.canTeleport = true;
    }

    private IEnumerator MovePlayerToPortal(Transform playerTransform, PlayerCooldown cooldown)
    {
        _playerGrab.enabled = false;
        cooldown.canTeleport = false;

        // 1. Mover al jugador hacia el centro del portal
        Vector3 startPos = playerTransform.position;
        Vector3 targetPos = transform.position;
        float timeElapsed = 0f;
        float moveDuration = 0.7f;

        _cubeAnimation.EnterPortalAnim(0.15f);
        while (timeElapsed < moveDuration)
        {
            timeElapsed += Time.deltaTime * _moveSpeed;
            playerTransform.position = Vector3.Lerp(startPos, targetPos, timeElapsed / moveDuration);
            yield return null;
        }

        // 2. Teletransportar
        playerTransform.position = _destination.position;
        _cubeAnimation.ExitPortalAnim();
        yield return new WaitForSeconds(cooldownTime);

        cooldown.canTeleport = true;
        _playerGrab.enabled = true;
    }
}