using System;
using System.Collections.Generic;
using UnityEngine;
namespace HorrorPrototype
{
    public enum ObjectiveKind { Tutorial, Password, Keys, Wood }
    public sealed class PrototypeLevel : MonoBehaviour
    {
        [SerializeField] private ObjectiveKind _kind;
        [SerializeField] private PrototypePlayer _player;
        [SerializeField] private PrototypeFlow _flow;
        [SerializeField] private string _password = "0372";
        [SerializeField] private int _requiredItems = 4;
        [SerializeField] private float _tutorialMoveDistance = 1f;
        private readonly HashSet<string> _items = new HashSet<string>();
        private readonly bool[] _clues = new bool[4];
        private int _stage, _lookEvents;
        private Vector3 _spawn;
        private bool _passwordSolved, _repaired, _escaped;
        private string _message = "";
        public event Action Changed;
        public event Action PasswordRequested;
        public event Action Escaped;
        public ObjectiveKind Kind => _kind;
        public int Count => _items.Count;
        public int Required => _requiredItems;
        public int TutorialStage => _stage;
        public bool Repaired => _repaired;
        public bool HasEscaped => _escaped;
        public string Message => _message;
        public PrototypePlayer Player => _player;
        public PrototypeFlow Flow => _flow;
        public bool GateReady => _kind == ObjectiveKind.Tutorial ? _stage >= 5 : _kind == ObjectiveKind.Password ? _passwordSolved : Count >= _requiredItems;
        public string Objective
        {
            get
            {
                if (_escaped) return "YOU ESCAPED";
                if (_kind == ObjectiveKind.Tutorial)
                {
                    string[] tasks = { "Move: WASD / left stick", "Look around: mouse / right stick", "Look at the green practice cube and press E / Cross", "Toggle flashlight: F / Square", "Use the practice ladder, then hold W / forward to reach the top", "Tutorial complete. Use the EXIT button." };
                    return "LEVEL 1 - TUTORIAL\n" + tasks[Mathf.Clamp(_stage, 0, tasks.Length - 1)];
                }
                if (_kind == ObjectiveKind.Password)
                {
                    string digits = "";
                    for (int i = 0; i < 4; i++) digits += (_clues[i] ? _password[i].ToString() : "?") + " ";
                    return "LEVEL 2 - PASSWORD\nClues " + Count + "/" + _requiredItems + "    Code: " + digits + (_passwordSolved ? "\nElevator unlocked. Enter cabin and use panel." : "\nFind all clues, then use the keypad.");
                }
                if (_kind == ObjectiveKind.Keys) return "LEVEL 3 - KEYS\nKeys " + Count + "/" + _requiredItems + (GateReady ? "\nElevator unlocked. Enter cabin and use panel." : "\nCollect the four gold key cubes. Avoid the monster.");
                return "LEVEL 4 - ESCAPE\nWood " + Count + "/" + _requiredItems + (_repaired ? "\nLadder repaired. Hold forward while climbing to escape." : "\nUse F / Square for light. Collect wood and repair the ladder.");
            }
        }
        private void Awake()
        {
            if (_password == null || _password.Length != 4 || !Array.TrueForAll(_password.ToCharArray(), char.IsDigit)) { Debug.LogError("Password must contain four digits.", this); _password = "0372"; }
            _spawn = _player.transform.position;
            _player.Moved += OnMoved; _player.Looked += OnLooked; _player.FlashlightToggled += OnFlashlight;
        }
        private void OnDestroy()
        {
            if (_player == null) return;
            _player.Moved -= OnMoved; _player.Looked -= OnLooked; _player.FlashlightToggled -= OnFlashlight;
        }
        private void OnMoved() { if (_kind == ObjectiveKind.Tutorial && _stage == 0 && Vector3.Distance(_spawn, _player.transform.position) >= _tutorialMoveDistance) Advance(); }
        private void OnLooked() { if (_kind == ObjectiveKind.Tutorial && _stage == 1 && ++_lookEvents >= 8) Advance(); }
        private void OnFlashlight() { if (_kind == ObjectiveKind.Tutorial && _stage == 3) Advance(); }
        private void Advance() { _stage++; _message = ""; Changed?.Invoke(); }
        public void Notify(string message) { _message = message; Changed?.Invoke(); }
        public string ClueLabel(int index) { return index >= 0 && index < 4 ? "Digit " + (index + 1) + ": " + _password[index] : "Invalid clue"; }
        public bool Collect(string id, ObjectiveKind kind, int digitIndex = -1)
        {
            if (_escaped || _flow.Busy || _player.Blocked || kind != _kind || string.IsNullOrWhiteSpace(id) || _items.Contains(id)) return false;
            if (_kind == ObjectiveKind.Tutorial && _stage != 2) { Notify("Complete the tutorial instruction first."); return false; }
            if (_kind == ObjectiveKind.Password && (digitIndex < 0 || digitIndex >= 4 || _clues[digitIndex])) return false;
            if (Count >= _requiredItems) return false;
            _items.Add(id);
            if (_kind == ObjectiveKind.Password) _clues[digitIndex] = true;
            if (_kind == ObjectiveKind.Tutorial) Advance();
            Notify(_kind == ObjectiveKind.Password ? "Collected " + ClueLabel(digitIndex) : "Item collected " + Count + "/" + _requiredItems);
            return true;
        }
        public void OpenPassword() { if (_kind == ObjectiveKind.Password && !_passwordSolved && !_flow.Busy) PasswordRequested?.Invoke(); }
        public bool SubmitPassword(string entered)
        {
            if (_kind != ObjectiveKind.Password || _flow.Busy) return false;
            if (_passwordSolved) return true;
            if (Count < _requiredItems) { Notify("Find all four clues first."); return false; }
            if (entered != _password) { Notify("Wrong password. Try again."); return false; }
            _passwordSolved = true; Notify("Correct password. Elevator unlocked."); return true;
        }
        public bool RepairLadder()
        {
            if (_kind == ObjectiveKind.Tutorial) return _stage >= 4;
            if (_kind != ObjectiveKind.Wood || Count < _requiredItems) { Notify("You need all four wood pieces."); return false; }
            _repaired = true; Notify("Ladder repaired. Interact again, then hold forward to climb."); return true;
        }
        public void CompleteClimb()
        {
            if (_kind == ObjectiveKind.Tutorial && _stage == 4) Advance();
            else if (_kind == ObjectiveKind.Wood && _repaired && !_escaped) { _escaped = true; Changed?.Invoke(); Escaped?.Invoke(); }
        }
    }
}
