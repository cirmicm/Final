using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HorrorPrototype
{
    public sealed class PrototypeFlow : MonoBehaviour
    {
        [SerializeField] private PrototypePlayer _player;
        [SerializeField] private CanvasGroup _fade;
        [SerializeField] private float _fadeDuration = 0.35f;

        private bool _busy;

        public static string RetryScene { get; private set; } = "Level1";
        public bool Busy => _busy;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetSession()
        {
            RetryScene = "Level1";
            Time.timeScale = 1f;
        }

        private void Awake()
        {
            Time.timeScale = 1f;
            if (_fade != null)
            {
                _fade.alpha = 1f;
                _fade.blocksRaycasts = false;
            }
        }

        private IEnumerator Start()
        {
            string scene = SceneManager.GetActiveScene().name;
            if (scene.StartsWith("Level")) RetryScene = scene;
            yield return FadeTo(0f);
        }

        public bool CanLoad(string name)
        {
            return !_busy &&
                   (name == "Starting_Menu" || name == "Death_Menu" || name == "Level1" || name == "Level2" || name == "Level3" || name == "Level4") &&
                   Application.CanStreamedLevelBeLoaded(name);
        }

        public void Load(string name)
        {
            if (CanLoad(name))
            {
                _busy = true;
                StartCoroutine(LoadRoutine(name));
            }
        }

        public void StartGame()
        {
            RetryScene = "Level1";
            Load("Level1");
        }

        public void Retry() => Load(RetryScene);
        public void MainMenu() => Load("Starting_Menu");

        public void Capture()
        {
            if (_busy) return;
            RetryScene = SceneManager.GetActiveScene().name;
            Load("Death_Menu");
        }

        public void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private IEnumerator LoadRoutine(string scene)
        {
            if (_player != null) _player.SetBlocked(true);
            if (_fade != null) _fade.blocksRaycasts = true;
            Time.timeScale = 1f;
            yield return FadeTo(1f);
            yield return SceneManager.LoadSceneAsync(scene, LoadSceneMode.Single);
        }

        private IEnumerator FadeTo(float target)
        {
            if (_fade == null) yield break;
            float start = _fade.alpha;
            float elapsed = 0f;
            while (elapsed < _fadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                _fade.alpha = Mathf.Lerp(start, target, Mathf.Clamp01(elapsed / _fadeDuration));
                yield return null;
            }
            _fade.alpha = target;
        }

        private void OnDestroy()
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
