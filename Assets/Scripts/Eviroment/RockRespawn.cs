using System.Collections;
using UnityEngine;

public class RockRespawn : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Rigidbody _rb;
    [SerializeField] private Transform _groundCheck;
    [SerializeField] private PlayerGrab _playerGrab;

    [Header("Respawn")]
    [SerializeField] private float _limit = -70f;
    [SerializeField] private Collider[] _collisions;
    [SerializeField] private LayerMask _killLayers;

    [Header("Ground Check")]
    [SerializeField] private LayerMask _groundLayers = ~0;
    [SerializeField] private float _groundRadius = 0.2f;

    public bool IsGrounded { get; private set; }

    private Vector3 _startPosition;
    private Quaternion _startRotation;
    private bool _isRespawning;

    private void Awake()
    {
        if (_rb == null) _rb = GetComponent<Rigidbody>();
        if (_collisions == null || _collisions.Length == 0)
            _collisions = GetComponentsInChildren<Collider>();
    }

    private void Start()
    {
        _startPosition = transform.position;
        _startRotation = transform.rotation;
    }

    private void FixedUpdate()
    {
        if (_groundCheck != null)
        {
            // Ignora los colliders propios de la piedra
            Collider[] hits = Physics.OverlapSphere(_groundCheck.position, _groundRadius, _groundLayers, QueryTriggerInteraction.Ignore);
            IsGrounded = false;
            foreach (Collider hit in hits)
            {
                if (hit.attachedRigidbody != _rb)
                {
                    IsGrounded = true;
                    break;
                }
            }
        }
    }

    private void Update()
    {
        if (!_isRespawning && _rb.position.y <= _limit)
            StartCoroutine(RespawnRockRoutine());
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_isRespawning) return;

        if ((_killLayers.value & (1 << other.gameObject.layer)) != 0)
            StartCoroutine(RespawnRockRoutine());
    }

    private IEnumerator RespawnRockRoutine()
    {
        _isRespawning = true;

        if (_playerGrab != null && _playerGrab._grabbedObject == gameObject)
            _playerGrab.Release();

        foreach (Collider col in _collisions)
            if (col != null) col.enabled = false;

        _rb.isKinematic = false;
        _rb.useGravity = true;
        _rb.linearVelocity = Vector3.zero;
        _rb.angularVelocity = Vector3.zero;

        _rb.position = _startPosition;
        _rb.rotation = _startRotation;
        transform.SetPositionAndRotation(_startPosition, _startRotation);

        yield return new WaitForFixedUpdate();

        foreach (Collider col in _collisions)
            if (col != null) col.enabled = true;

        _rb.linearVelocity = Vector3.zero;
        _rb.angularVelocity = Vector3.zero;

        _isRespawning = false;
    }

    private void OnDrawGizmosSelected()
    {
        if (_groundCheck == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(_groundCheck.position, _groundRadius);
    }
}