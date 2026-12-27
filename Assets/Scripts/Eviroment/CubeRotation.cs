using UnityEngine;
using System.Collections;

public class CubeRotation : MonoBehaviour
{
    [Header("Rotation Settings")]
    [SerializeField] private float _rotationSpeed = 200f;
    public float _rotationTurn = 90f;
    public float _rotateCooldown = 2f;

    [Header("Rotation States")]
    public bool _shouldRotate = false;
    public bool _canRotate = false;
    public bool _isInCooldown = false;
    public bool _didRotate = false;
    public bool isChildCube = false;

    public CameraChange _cameraChange;

    private Quaternion _targetRotation;
    private CubeAnimation _cubeAnimation;

    private void Awake()
    {
        _cameraChange = FindFirstObjectByType<CameraChange>();
    }

    private void Start()
    {
        _cubeAnimation = FindAnyObjectByType<CubeAnimation>();
    }

    private void Update()
    {
        if (_shouldRotate)
        {
            transform.rotation = Quaternion.RotateTowards( transform.rotation, _targetRotation, _rotationSpeed * Time.deltaTime);

            if (Quaternion.Angle(transform.rotation, _targetRotation) < 0.1f)
            {
                transform.rotation = _targetRotation;
                _shouldRotate = false;
            }
        }
    }

    public void SetCanRotate(bool canRotate)
    {
        _canRotate = canRotate;
    }

    public void RotateCube(Vector3 rotationAxis, Transform player)
    {
        if (isChildCube) return;

        if (_canRotate && !_shouldRotate && !_isInCooldown)
        {
            Quaternion newTargetRotation =Quaternion.AngleAxis(_rotationTurn, rotationAxis) * transform.rotation;

            if (Quaternion.Angle(transform.rotation, newTargetRotation) > 0.1f)
            {
                _cubeAnimation.IgnoreStretchAndSquash(1f);

                _targetRotation = newTargetRotation;
                _shouldRotate = true;
                _didRotate = true;

                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.soundSource.PlayOneShot(AudioManager.Instance._turning);
                }

                StartCoroutine(RotationCooldown());
            }
        }
    }

    private IEnumerator RotationCooldown()
    {
        _isInCooldown = true;
        _cameraChange._canChange = false;

        yield return new WaitForSeconds(_rotateCooldown);

        _isInCooldown = false;
        _cameraChange._canChange = true;
    }
}