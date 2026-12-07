using UnityEngine;
namespace HorrorPrototype
{
    public sealed class PrototypeUI : MonoBehaviour
    {
        [SerializeField] private PrototypeFlow _flow;
        [SerializeField] private PrototypeLevel _level;
        [SerializeField] private PrototypePlayer _player;
        [SerializeField] private UnityEngine.EventSystems.EventSystem _eventSystem;
        [SerializeField] private GameObject _hud, _pausePanel, _keypadPanel, _endingPanel, _controlsPanel;
        [SerializeField] private TMPro.TMP_Text _objectiveText, _promptText, _messageText, _codeText;
        [SerializeField] private UnityEngine.UI.Selectable _firstMain, _firstPause, _firstKeypad, _firstEnding, _firstControls;
        private string _entry = "";
        private bool _paused, _keypad, _ending;
        private float _messageUntil;
        private void Awake()
        {
            if (_player != null) { _player.PauseRequested += TogglePause; _player.TargetChanged += SetPrompt; }
            if (_level != null) { _level.Changed += Refresh; _level.PasswordRequested += OpenKeypad; _level.Escaped += ShowEnding; }
        }
        private void Start()
        {
            if (_level == null) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; Select(_firstMain); }
            else { _player.SetBlocked(false); Refresh(); }
        }
        private void OnDestroy()
        {
            if (_player != null) { _player.PauseRequested -= TogglePause; _player.TargetChanged -= SetPrompt; }
            if (_level != null) { _level.Changed -= Refresh; _level.PasswordRequested -= OpenKeypad; _level.Escaped -= ShowEnding; }
            Time.timeScale = 1f;
        }
        private void Select(UnityEngine.UI.Selectable first)
        {
            if (_eventSystem == null) return;
            _eventSystem.SetSelectedGameObject(null);
            if (first != null) _eventSystem.SetSelectedGameObject(first.gameObject);
        }
        private void SetPrompt(string prompt) { if (_promptText != null) _promptText.text = string.IsNullOrEmpty(prompt) ? "" : "[E / Cross] " + prompt; }
        private void Refresh()
        {
            if (_objectiveText != null) _objectiveText.text = _level.Objective;
            if (_messageText != null) { _messageText.text = _level.Message; _messageUntil = Time.unscaledTime + 5f; }
        }
        private void Update() { if (_messageText != null && !_keypad && Time.unscaledTime > _messageUntil) _messageText.text = ""; }
        public void TogglePause()
        {
            if (_level == null || _flow.Busy || _ending) return;
            if (_keypad) { CloseKeypad(); return; }
            _paused = !_paused; _pausePanel.SetActive(_paused);
            _hud.SetActive(!_paused); _player.SetBlocked(_paused); Time.timeScale = _paused ? 0f : 1f;
            if (_paused) Select(_firstPause);
        }
        public void Resume() { if (_paused) TogglePause(); }
        public void OpenControls() { _controlsPanel.SetActive(true); Select(_firstControls); }
        public void CloseControls() { _controlsPanel.SetActive(false); Select(_firstMain); }
        public void OpenKeypad()
        {
            if (_flow.Busy || _ending) return;
            _keypad = true; _entry = ""; _codeText.text = "_ _ _ _";
            _keypadPanel.SetActive(true); _player.SetBlocked(true); Time.timeScale = 0f; Select(_firstKeypad);
        }
        public void AppendDigit(string digit)
        {
            if (!_keypad || digit == null || digit.Length != 1 || digit[0] < '0' || digit[0] > '9' || _entry.Length >= 4) return;
            _entry += digit; UpdateCode();
        }
        public void ClearCode() { _entry = ""; UpdateCode(); }
        public void Backspace() { if (_entry.Length > 0) _entry = _entry.Substring(0, _entry.Length - 1); UpdateCode(); }
        private void UpdateCode() { _codeText.text = _entry.PadRight(4, '_'); }
        public void SubmitCode()
        {
            if (_entry.Length != 4) { _level.Notify("Enter exactly four digits."); return; }
            if (_level.SubmitPassword(_entry)) CloseKeypad(); else ClearCode();
        }
        public void CloseKeypad()
        {
            _keypad = false; _keypadPanel.SetActive(false); Time.timeScale = 1f; _player.SetBlocked(false); Refresh();
        }
        private void ShowEnding()
        {
            _ending = true; _endingPanel.SetActive(true); _hud.SetActive(false);
            _player.SetBlocked(true); Time.timeScale = 0f; Select(_firstEnding);
        }
    }
}
