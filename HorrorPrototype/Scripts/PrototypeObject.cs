using System.Collections;
using UnityEngine;
namespace HorrorPrototype
{
    public enum ObjectRole { Collectible, Keypad, Elevator, Ladder }
    public sealed class PrototypeObject : PrototypeInteractable
    {
        [SerializeField] private ObjectRole _role;
        [SerializeField] private PrototypeLevel _level;
        [SerializeField] private ObjectiveKind _kind;
        [SerializeField] private string _itemId;
        [SerializeField] private int _digitIndex = -1;
        [SerializeField] private string _label = "Use";
        [Header("Exit")]
        [SerializeField] private string _nextScene = "Level2";
        [SerializeField] private BoxCollider _cabin;
        [SerializeField] private Transform _leftDoor, _rightDoor;
        [SerializeField] private float _doorOffset = 1.5f;
        [SerializeField] private float _doorSpeed = 2f;
        [Header("Ladder")]
        [SerializeField] private Transform _bottom, _landing;
        [SerializeField] private GameObject _missingRungs;
        private Vector3 _leftClosed, _rightClosed;
        private bool _closing, _collected;
        public ObjectRole Role => _role;
        public string ItemId => _itemId;
        public int DigitIndex => _digitIndex;
        public override string Prompt => _role == ObjectRole.Collectible && _kind == ObjectiveKind.Password ? "Collect " + _level.ClueLabel(_digitIndex) : _label;
        private void Awake()
        {
            if (_leftDoor != null) _leftClosed = _leftDoor.localPosition;
            if (_rightDoor != null) _rightClosed = _rightDoor.localPosition;
        }
        private void Update()
        {
            if (_role != ObjectRole.Elevator || _leftDoor == null || _rightDoor == null) return;
            bool open = _level.GateReady && !_closing;
            _leftDoor.localPosition = Vector3.MoveTowards(_leftDoor.localPosition, _leftClosed + (open ? Vector3.left * _doorOffset : Vector3.zero), _doorSpeed * Time.deltaTime);
            _rightDoor.localPosition = Vector3.MoveTowards(_rightDoor.localPosition, _rightClosed + (open ? Vector3.right * _doorOffset : Vector3.zero), _doorSpeed * Time.deltaTime);
        }
        public override void Interact()
        {
            if (_level.Flow.Busy || _level.Player.Blocked || _closing) return;
            switch (_role)
            {
                case ObjectRole.Collectible:
                    if (!_collected && _level.Collect(_itemId, _kind, _digitIndex)) { _collected = true; gameObject.SetActive(false); }
                    break;
                case ObjectRole.Keypad: _level.OpenPassword(); break;
                case ObjectRole.Elevator: TryExit(); break;
                case ObjectRole.Ladder:
                    if (_kind == ObjectiveKind.Wood && !_level.Repaired)
                    {
                        if (_level.RepairLadder() && _missingRungs != null) _missingRungs.SetActive(true);
                        return;
                    }
                    if (_kind == ObjectiveKind.Tutorial && !_level.RepairLadder()) { _level.Notify("Follow the tutorial instructions first."); return; }
                    _level.Player.BeginClimb(_bottom.position, _landing.position, _level.CompleteClimb);
                    break;
            }
        }
        private void TryExit()
        {
            if (!_level.GateReady) { _level.Notify("Exit locked. Complete this floor's objective first."); return; }
            if (_cabin != null && !_cabin.bounds.Contains(_level.Player.transform.position + Vector3.up)) { _level.Notify("Step inside the elevator cabin first."); return; }
            if (!_level.Flow.CanLoad(_nextScene)) { _level.Notify("Next scene is missing from build settings."); return; }
            if (_leftDoor == null) { _level.Flow.Load(_nextScene); return; }
            _closing = true; _level.Player.SetBlocked(true); StartCoroutine(CloseAndTravel());
        }
        private IEnumerator CloseAndTravel()
        {
            while (Vector3.Distance(_leftDoor.localPosition, _leftClosed) > 0.01f || Vector3.Distance(_rightDoor.localPosition, _rightClosed) > 0.01f) yield return null;
            yield return new WaitForSeconds(0.3f);
            _level.Flow.Load(_nextScene);
        }
    }
}
