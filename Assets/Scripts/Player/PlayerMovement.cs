using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public PlayerInputReader inputReader; // Asignar en el Inspector

    [SerializeField] private Rigidbody _rb;
    [SerializeField] private float _speed = 5;
    [SerializeField] private float _turnSpeed = 500;
    [SerializeField] private float groundCheckDistance = 5f;
    [SerializeField] private PlayerAnimationController _playerAnimator;
    [SerializeField] private PlayerTransformation _playerTransformation;
    [SerializeField] private PlayerGrab _playerGrab;
    public Vector3 _input;
    public bool _movementBlocked = false;
    private CameraChange _cameraChange;
    public CubeRotation _currentCube;

    private Transform _currentFigure;
    private string _minimapLayerName = "Enviroment";
    private string _defaultLayerName = "Default";
    [SerializeField] private Transform _groundCheck;
    [SerializeField] private LayerMask _layerMask;

    private void Awake()
    {
        _cameraChange = FindAnyObjectByType<CameraChange>();
        _playerGrab = FindAnyObjectByType<PlayerGrab>();
    }
    private void Start()
    {
        //  _currentCube.StartBlinking();
    }

    void Update()
    {
        if (_movementBlocked)
        {
            _input = Vector3.zero;
            return;
        }


        CheckCurrentCube();

        if (!_cameraChange._isIsometric && _currentCube._canRotate/* && _playerTransformation.CanTransform()*/)
        {
            Rotating();
        }
        else
        {
            return;
        }
    }

    void FixedUpdate()
    {
        if (_movementBlocked)
        {
            _input = Vector3.zero;
            _rb.linearVelocity = new Vector3(0f, _rb.linearVelocity.y, 0f);
            return;
        }
        else
        {
            GatherInput();
            Move();

            if (_cameraChange._isIsometric)
            {
                Look();
            }
        }
    }

    void GatherInput()
    {
        Vector2 input2D = inputReader.MoveInput;
        Vector3 rawInput = new Vector3(input2D.x, 0, input2D.y);

        if (_cameraChange._isIsometric && Camera.main != null)
        {
            Vector3 camForward = Camera.main.transform.forward;
            Vector3 camRight = Camera.main.transform.right;

            camForward.y = 0;
            camRight.y = 0;

            camForward.Normalize();
            camRight.Normalize();

            _input = (camForward * rawInput.z + camRight * rawInput.x).normalized;
        }
        else
        {
            _input = rawInput.normalized;
        }
    }
    /*
        void Move()
        {
            if (PlayerDash.IsAnyDashing)
                return;

            if (_cameraChange._isIsometric)
            {
                if (_input != Vector3.zero && !_cameraChange._cinematicPlaying)
                {
                    Vector3 moveDir = _input * _speed;
                    _rb.linearVelocity = new Vector3(moveDir.x, _rb.linearVelocity.y, moveDir.z);
                    _playerAnimator.PlayAnimation("Walk");
                }
                else
                {
                    _rb.linearVelocity = new Vector3(0, _rb.linearVelocity.y, 0);
                    _playerAnimator.PlayAnimation("Idle");
                    Debug.Log("Idle");

                }

                _rb.constraints = RigidbodyConstraints.FreezeRotation;
            }
            else
            {
                _rb.linearVelocity = Vector3.zero;
                _rb.constraints = RigidbodyConstraints.FreezeAll;
            }
        }
        */

    void Move()
    {
        if (PlayerDash.IsAnyDashing)
            return;

        if (_cameraChange._isIsometric)
        {
            if (_input != Vector3.zero && !_cameraChange._cinematicPlaying)
            {
                Vector3 moveDir = _input * _speed;

                _rb.linearVelocity = new Vector3(moveDir.x,_rb.linearVelocity.y, moveDir.z );

                if (_playerGrab.isGrabbed)
                    _playerAnimator.PlayAnimation("WalkAndGrab");
                else
                    _playerAnimator.PlayAnimation("Walk");
            }
            else
            {
                _rb.linearVelocity = new Vector3(0f, _rb.linearVelocity.y, 0f);

                if (_playerGrab.isGrabbed)
                    _playerAnimator.PlayAnimation("IdleGrab");
                else
                    _playerAnimator.PlayAnimation("Idle");
            }

            _rb.constraints = RigidbodyConstraints.FreezeRotation;
        }
        else
        {
            _rb.linearVelocity = Vector3.zero;
            _rb.constraints = RigidbodyConstraints.FreezeAll;
        }
    }


    void Look()
    {
        if (_input != Vector3.zero)
        {
            Quaternion rotation = Quaternion.LookRotation(_input, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, rotation, _turnSpeed * Time.fixedDeltaTime);
        }
    }

    public void Rotating()
    {
        if (_input == Vector3.zero) return;

        Vector3 upAxis = Vector3.right;
        Vector3 downAxis = Vector3.left;
        Vector3 leftAxis = Vector3.forward;
        Vector3 rightAxis = Vector3.back;

        Vector3 rotationAxis = Vector3.zero;

        if (_input.z > 0.5f)
            rotationAxis = upAxis;
        else if (_input.z < -0.5f)
            rotationAxis = downAxis;
        else if (_input.x < -0.5f)
            rotationAxis = leftAxis;
        else if (_input.x > 0.5f)
            rotationAxis = rightAxis;

        if (rotationAxis != Vector3.zero)
        {
            // Verificar cubo debajo
            if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, groundCheckDistance + 0.5f))
            {
                CubeRotation detectedCube = hit.collider.GetComponent<CubeRotation>();
                if (detectedCube != null)
                {
                    _currentCube = detectedCube;
                  //  _currentCube.StartBlinking();
                }
            }

            if (_currentCube != null)
            {
                _currentCube.RotateCube(rotationAxis, transform);
            }
        }
    }

    void CheckCurrentCube()
    {
        if (Physics.Raycast(_groundCheck.position, Vector3.down, out RaycastHit hit, groundCheckDistance, _layerMask))
        {
            CubeRotation detectedCube = hit.collider.GetComponent<CubeRotation>();

            if (detectedCube == null)
            {
                detectedCube = hit.collider.GetComponentInParent<CubeRotation>();
            }

            if (detectedCube != null && detectedCube != _currentCube)
            {
            //    _currentCube?.StopOutline();

                _currentCube = detectedCube;

           //     _currentCube.StartOutline();

                Debug.Log($"CURRENT CUBE: {_currentCube.name}");
            }

            if (detectedCube == null)
                return;

            Transform currentFigure = detectedCube.transform;

            if (_currentFigure != currentFigure)
            {
                if (_currentFigure != null)
                {
                    int defaultLayer =
                        LayerMask.NameToLayer(_defaultLayerName);

                    foreach (Transform t in _currentFigure.GetComponentsInChildren<Transform>(true))
                    {
                        if (t.gameObject.layer == LayerMask.NameToLayer("MirrorObjects"))
                            continue;

                        if (t.CompareTag("Player"))
                            continue;

                        t.gameObject.layer = defaultLayer;
                    }
                }

                int minimapLayer = LayerMask.NameToLayer(_minimapLayerName);

                foreach (Transform t in currentFigure.GetComponentsInChildren<Transform>(true))
                {
                    if (t.gameObject.layer == LayerMask.NameToLayer("MirrorObjects"))
                        continue;

                    if (t.CompareTag("Player"))
                        continue;

                    t.gameObject.layer = minimapLayer;
                }

                _currentFigure = currentFigure;
            }
        }
    }
}