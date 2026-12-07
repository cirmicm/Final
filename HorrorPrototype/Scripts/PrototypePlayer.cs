using System;
using UnityEngine;
namespace HorrorPrototype
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PrototypePlayer : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Camera _view;
        [SerializeField] private Light _flashlight;
        [SerializeField] private UnityEngine.InputSystem.InputActionAsset _actions;
        [Header("Movement")]
        [SerializeField] private float _speed = 3.4f;
        [SerializeField] private float _mouseSensitivity = 0.12f;
        [SerializeField] private float _stickSensitivity = 110f;
        [SerializeField] private float _gravity = -18f;
        [SerializeField] private float _interactionRange = 2.8f;
        [SerializeField] private float _climbSpeed = 1.4f;
        private CharacterController _body;
        private UnityEngine.InputSystem.InputActionAsset _runtimeActions;
        private Vector2 _move, _mouseLook, _stickLook;
        private float _pitch, _verticalSpeed;
        private bool _blocked, _climbing;
        private Vector3 _climbBottom, _climbTop;
        private Action _climbComplete;
        private PrototypeInteractable _target;
        public event Action Moved;
        public event Action Looked;
        public event Action FlashlightToggled;
        public event Action PauseRequested;
        public event Action<string> TargetChanged;
        public Camera View => _view;
        public bool Blocked => _blocked;
        public bool Climbing => _climbing;
        public Vector2 MovementInput => _move;
        public bool FlashlightOn => _flashlight != null && _flashlight.enabled;
        private void Awake()
        {
            _body = GetComponent<CharacterController>();
            _runtimeActions = Instantiate(_actions);
            _runtimeActions.FindAction("Gameplay/Move").performed += c => _move = c.ReadValue<Vector2>();
            _runtimeActions.FindAction("Gameplay/Move").canceled += c => _move = Vector2.zero;
            _runtimeActions.FindAction("Gameplay/LookMouse").performed += c => _mouseLook = c.ReadValue<Vector2>();
            _runtimeActions.FindAction("Gameplay/LookStick").performed += c => _stickLook = c.ReadValue<Vector2>();
            _runtimeActions.FindAction("Gameplay/LookStick").canceled += c => _stickLook = Vector2.zero;
            _runtimeActions.FindAction("Gameplay/Interact").performed += c => TryInteract();
            _runtimeActions.FindAction("Gameplay/Flashlight").performed += c => ToggleFlashlight();
            _runtimeActions.FindAction("Gameplay/Pause").performed += c => PauseRequested?.Invoke();
            _runtimeActions.FindAction("Gameplay/Cancel").performed += c => CancelClimb();
        }
        private void OnEnable() { if (_runtimeActions != null) _runtimeActions.Enable(); }
        private void OnDisable() { if (_runtimeActions != null) _runtimeActions.Disable(); }
        private void OnDestroy() { if (_runtimeActions != null) Destroy(_runtimeActions); }
        public void SetBlocked(bool blocked)
        {
            _blocked = blocked;
            Cursor.lockState = blocked ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = blocked;
            if (blocked) { _target = null; TargetChanged?.Invoke(""); }
        }
        public void ToggleFlashlight()
        {
            if (_blocked || _flashlight == null) return;
            _flashlight.enabled = !_flashlight.enabled;
            FlashlightToggled?.Invoke();
        }
        public void TryInteract()
        {
            if (_blocked || _climbing) return;
            RefreshTarget();
            if (_target != null) _target.Interact();
        }
        private void RefreshTarget()
        {
            PrototypeInteractable next = null;
            if (Physics.Raycast(_view.transform.position, _view.transform.forward, out RaycastHit hit, _interactionRange, ~0, QueryTriggerInteraction.Ignore))
                next = hit.collider.GetComponentInParent<PrototypeInteractable>();
            if (next == _target) return;
            _target = next;
            TargetChanged?.Invoke(_target == null ? "" : _target.Prompt);
        }
        private void Update()
        {
            if (_blocked) { _mouseLook = Vector2.zero; return; }
            Vector2 look = _mouseLook * _mouseSensitivity + _stickLook * (_stickSensitivity * Time.deltaTime);
            _mouseLook = Vector2.zero;
            transform.Rotate(0f, look.x, 0f);
            _pitch = Mathf.Clamp(_pitch - look.y, -80f, 80f);
            _view.transform.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
            if (look.sqrMagnitude > 0.005f) Looked?.Invoke();
            if (_climbing)
            {
                float y = Mathf.Clamp(transform.position.y + _move.y * _climbSpeed * Time.deltaTime, _climbBottom.y, _climbTop.y);
                _body.Move(new Vector3(_climbBottom.x - transform.position.x, y - transform.position.y, _climbBottom.z - transform.position.z));
                if (transform.position.y >= _climbTop.y - 0.03f)
                {
                    var callback = _climbComplete;
                    _climbing = false; _climbComplete = null;
                    Teleport(_climbTop); callback?.Invoke();
                }
                return;
            }
            if (_body.isGrounded && _verticalSpeed < 0f) _verticalSpeed = -2f;
            _verticalSpeed += _gravity * Time.deltaTime;
            Vector3 planar = transform.TransformDirection(new Vector3(_move.x, 0f, _move.y));
            planar = Vector3.ClampMagnitude(planar, 1f) * _speed;
            Vector3 before = transform.position;
            _body.Move((planar + Vector3.up * _verticalSpeed) * Time.deltaTime);
            if ((transform.position - before).sqrMagnitude > 0.00000001f && _move.sqrMagnitude > 0.05f) Moved?.Invoke();
            RefreshTarget();
        }
        public void BeginClimb(Vector3 bottom, Vector3 landing, Action completed)
        {
            if (_blocked || _climbing) return;
            _climbBottom = bottom; _climbTop = landing; _climbComplete = completed;
            Teleport(bottom); _climbing = true; _target = null;
            TargetChanged?.Invoke("Hold W / left stick forward to climb. S to descend. C / Circle to return.");
        }
        public void CancelClimb()
        {
            if (!_climbing || _blocked) return;
            _climbing = false; _climbComplete = null; Teleport(_climbBottom);
            TargetChanged?.Invoke("");
        }
        public void Teleport(Vector3 position)
        {
            _body.enabled = false; transform.position = position; _body.enabled = true; _verticalSpeed = 0f;
        }
    }
}
