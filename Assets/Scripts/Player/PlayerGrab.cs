using System.Collections.Generic;
using UnityEngine;

public class PlayerGrab : MonoBehaviour
{
    public float _grabRange = 2f;
    public Transform _grabPoint;

    public GameObject _grabbedObject;
    private Rigidbody _grabbedRb;
    private RigidbodyConstraints _originalConstraints;

    public bool isGrabbed = false;
    public bool _canGrab = false;

    private PlayerInputReader _input;
    private bool _grabButtonHandled = false;

    // Colliders de la piedra mientras está agarrada (se vuelven trigger)
    private Collider[] _heldCols;
    private bool[] _heldColsWasTrigger;

    // Piedras a las que ya se les ignoró la colisión con el jugador
    private readonly HashSet<GameObject> _registeredMovables = new HashSet<GameObject>();

    [SerializeField] private PlayerAnimationController _playerAnimator;
    [SerializeField] private Transform _playerRoot;

    private void Awake()
    {
        _input = FindFirstObjectByType<PlayerInputReader>();
        if (_playerRoot == null) _playerRoot = transform.root;
    }

    private void Start()
    {
        // Registrar todas las piedras que ya existen en la escena
        foreach (GameObject movable in GameObject.FindGameObjectsWithTag("Movable"))
        {
            RegisterMovable(movable);
        }
    }

    void Update()
    {
        if (_input == null) return;

        bool grabInput = _input.GrabPressed || Input.GetKeyDown(KeyCode.F);

        if (grabInput)
        {
            if (!_grabButtonHandled)
            {
                if (_grabbedObject == null)
                    TryGrab();
                else
                    Release();

                _grabButtonHandled = true;
            }
        }
        else
        {
            _grabButtonHandled = false;
        }

        if (_grabbedObject != null)
        {
            MoveGrabbedObject();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Movable"))
        {
            // Por si la piedra se creó después (respawn, instanciada, etc.)
            RegisterMovable(other.attachedRigidbody != null ? other.attachedRigidbody.gameObject : other.gameObject);

            _canGrab = true;
            MeshRenderer _renderer = other.gameObject.GetComponentInChildren<MeshRenderer>();
            if (_renderer != null) _renderer.material.color = Color.gray;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Movable"))
        {
            _canGrab = false;
            MeshRenderer _renderer = other.gameObject.GetComponentInChildren<MeshRenderer>();
            if (_renderer != null) _renderer.material.color = Color.white;
        }
    }

    // Hace que los colliders SÓLIDOS del jugador atraviesen la piedra.
    // Los triggers del jugador (detección de agarre) no se tocan.
    public void RegisterMovable(GameObject movable)
    {
        if (movable == null || _registeredMovables.Contains(movable)) return;
        _registeredMovables.Add(movable);

        Collider[] stoneCols = movable.GetComponentsInChildren<Collider>();
        Collider[] playerCols = _playerRoot.GetComponentsInChildren<Collider>();

        foreach (Collider p in playerCols)
        {
            if (p == null || p.isTrigger) continue;

            foreach (Collider s in stoneCols)
            {
                if (s != null)
                    Physics.IgnoreCollision(p, s, true);
            }
        }
    }

    void TryGrab()
    {
        if (!_canGrab) return;

        Collider[] hits = Physics.OverlapSphere(transform.position, _grabRange);
        foreach (var hit in hits)
        {
            if (hit.CompareTag("Movable"))
            {
                _grabbedObject = hit.gameObject;
                _grabbedRb = _grabbedObject.GetComponent<Rigidbody>();

                RegisterMovable(_grabbedObject);

                if (_grabbedRb != null)
                {
                    _originalConstraints = _grabbedRb.constraints;
                    _grabbedRb.isKinematic = true;
                    _grabbedRb.constraints = RigidbodyConstraints.None;
                }

                // La piedra agarrada no debe empujar ni chocar con nada
                MakeHeldCollidersTrigger();

                isGrabbed = true;
                break;
            }
        }
    }

    void MoveGrabbedObject()
    {
        MeshRenderer _renderer = _grabbedObject.GetComponentInChildren<MeshRenderer>();
        if (_renderer != null) _renderer.material.color = Color.grey;
        isGrabbed = true;
        _grabbedObject.transform.position = _grabPoint.position;
    }

    // Público para poder soltar el objeto desde otros scripts (portal, respawn)
    public void Release()
    {
        if (_grabbedObject == null) return;

        Debug.Log("Release object");
        isGrabbed = false;

        // Devolver los colliders a su estado original (sólidos)
        RestoreHeldColliders();

        if (_grabbedRb != null)
        {
            _grabbedRb.isKinematic = false;
            _grabbedRb.constraints = _originalConstraints;
        }

        MeshRenderer rend = _grabbedObject.GetComponentInChildren<MeshRenderer>();
        if (rend != null) rend.material.color = Color.white;

        _grabbedObject = null;
        _grabbedRb = null;
    }

    private void MakeHeldCollidersTrigger()
    {
        _heldCols = _grabbedObject.GetComponentsInChildren<Collider>();
        _heldColsWasTrigger = new bool[_heldCols.Length];

        for (int i = 0; i < _heldCols.Length; i++)
        {
            _heldColsWasTrigger[i] = _heldCols[i].isTrigger;
            _heldCols[i].isTrigger = true;
        }
    }

    private void RestoreHeldColliders()
    {
        if (_heldCols == null) return;

        for (int i = 0; i < _heldCols.Length; i++)
        {
            if (_heldCols[i] != null)
                _heldCols[i].isTrigger = _heldColsWasTrigger[i];
        }

        _heldCols = null;
        _heldColsWasTrigger = null;
    }
}