using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public sealed class PlayerController : MonoBehaviour
{
    [SerializeField] private InputActionReference _moveAction;
    [SerializeField] private InputActionReference _jumpAction;
    [SerializeField] private PlayerControllerSettingsSO _settings;
    [SerializeField] private UnityEvent _onJump = new();
    private Rigidbody _rb;
    private Vector2 _movement;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        _moveAction.action.Enable();
        _jumpAction.action.Enable();
    }

    private void Update()
    {
        _movement = _moveAction.action.ReadValue<Vector2>();

        if (_jumpAction.action.WasPressedThisFrame())
            _onJump.Invoke();
    }

    private void FixedUpdate()
    {
        Vector3 direction = new(_movement.x, 0f, _movement.y);
        Vector3 velocity = direction * _settings.MoveSpeed;
        _rb.linearVelocity = new Vector3(velocity.x, _rb.linearVelocity.y, velocity.z);
    }

    private void OnDisable()
    {
        _moveAction.action.Disable();
        _jumpAction.action.Disable();
    }
}
