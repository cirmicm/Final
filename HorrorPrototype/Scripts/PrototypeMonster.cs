using UnityEngine;
namespace HorrorPrototype
{
    public enum MonsterState { Patrol, Chase, Return, Disabled }
    [RequireComponent(typeof(UnityEngine.AI.NavMeshAgent))]
    public sealed class PrototypeMonster : MonoBehaviour
    {
        [SerializeField] private PrototypePlayer _player;
        [SerializeField] private PrototypeFlow _flow;
        [SerializeField] private Transform[] _patrolPoints;
        [SerializeField] private float _visionRange = 9f;
        [SerializeField] private float _catchDistance = 0.85f;
        [SerializeField] private float _loseSightTime = 2.5f;
        [SerializeField] private float _safeLobbyZ = 14.8f;
        [SerializeField] private float _patrolSpeed = 1.2f;
        [SerializeField] private float _chaseSpeed = 2.3f;
        [SerializeField] private float _repathInterval = 0.2f;
        private UnityEngine.AI.NavMeshAgent _agent;
        private int _patrolIndex;
        private float _lastSeen = -100f, _nextPath;
        private Vector3 _lastKnown;
        public MonsterState State { get; private set; }
        public bool PlayerSafe => _player != null && _player.transform.position.z >= _safeLobbyZ;
        private void Awake() { _agent = GetComponent<UnityEngine.AI.NavMeshAgent>(); }
        private void Start()
        {
            if (!ResolveSceneReferences())
            {
                Debug.LogError("Monster needs a PrototypeLevel with a player and scene flow in the same scene.", this);
                State = MonsterState.Disabled;
                return;
            }
            if (!_agent.enabled)
            {
                Debug.LogError("Monster NavMeshAgent is disabled.", this);
                State = MonsterState.Disabled;
                return;
            }
            if (!_agent.isOnNavMesh && UnityEngine.AI.NavMesh.SamplePosition(transform.position, out UnityEngine.AI.NavMeshHit hit, 2f, _agent.areaMask)) _agent.Warp(hit.position);
            if (!_agent.isOnNavMesh) { Debug.LogError("Monster is not on its baked NavMesh. Place it on a walkable part of this scene's matching NavMesh.", this); State = MonsterState.Disabled; }
        }
        private bool ResolveSceneReferences()
        {
            // Prefab assets cannot retain references to objects belonging to a scene.
            // Resolve once, locally to this instance's scene, not in Update.
            PrototypeLevel sceneLevel = null;
            foreach (var root in gameObject.scene.GetRootGameObjects())
            {
                foreach (var level in root.GetComponentsInChildren<PrototypeLevel>(true))
                {
                    if (level.isActiveAndEnabled) { sceneLevel = level; break; }
                }
                if (sceneLevel != null) break;
            }
            if (sceneLevel != null)
            {
                if (_player == null || _player.gameObject.scene != gameObject.scene) _player = sceneLevel.Player;
                if (_flow == null || _flow.gameObject.scene != gameObject.scene) _flow = sceneLevel.Flow;
            }
            _patrolPoints = System.Array.FindAll(_patrolPoints ?? System.Array.Empty<Transform>(),
                point => point != null && point.gameObject.scene == gameObject.scene);
            if (_patrolPoints.Length == 0 && sceneLevel != null)
            {
                var sceneRoot = sceneLevel.transform.root;
                for (int i = 0; i < sceneRoot.childCount; i++)
                {
                    var child = sceneRoot.GetChild(i);
                    if (child.name != "PatrolPoints") continue;
                    var points = new System.Collections.Generic.List<Transform>();
                    for (int j = 0; j < child.childCount; j++) points.Add(child.GetChild(j));
                    _patrolPoints = points.ToArray();
                    break;
                }
            }
            if (sceneLevel != null)
            {
                foreach (var volume in sceneLevel.transform.root.GetComponentsInChildren<Unity.AI.Navigation.NavMeshModifierVolume>(true))
                {
                    if (volume.name != "SafeLobby_NoEnemyNav" || !volume.isActiveAndEnabled) continue;
                    _safeLobbyZ = volume.transform.TransformPoint(volume.center).z - Mathf.Abs(volume.transform.lossyScale.z * volume.size.z) * 0.5f;
                    break;
                }
            }
            if (_patrolPoints.Length == 0) Debug.LogWarning("Monster has no patrol points. It can chase a visible player, but needs this scene's PatrolPoints for patrol movement.", this);
            return _player != null && _flow != null && _player.View != null;
        }
        public bool CanSeePlayer()
        {
            if (PlayerSafe || _player.Blocked) return false;
            Vector3 origin = transform.position + Vector3.up * 1.55f;
            Vector3 delta = _player.View.transform.position - origin;
            if (delta.sqrMagnitude > _visionRange * _visionRange) return false;
            bool obstructed = Physics.Raycast(origin, delta.normalized, out RaycastHit hit, delta.magnitude, ~0, QueryTriggerInteraction.Ignore);
            return !obstructed || hit.transform.IsChildOf(_player.transform);
        }
        private void Update()
        {
            if (State == MonsterState.Disabled || !_agent.isOnNavMesh) return;
            if (_flow.Busy || _player.Blocked || Time.timeScale == 0f) { _agent.isStopped = true; return; }
            _agent.isStopped = false;
            bool sees = CanSeePlayer();
            if (sees)
            {
                State = MonsterState.Chase; _lastSeen = Time.time; _lastKnown = _player.transform.position;
                if (Vector3.Distance(transform.position, _player.transform.position) <= _catchDistance)
                { State = MonsterState.Disabled; _agent.isStopped = true; _flow.Capture(); return; }
            }
            else if (State == MonsterState.Chase && (PlayerSafe || Time.time - _lastSeen > _loseSightTime)) State = MonsterState.Return;
            _agent.speed = State == MonsterState.Chase ? _chaseSpeed : _patrolSpeed;
            if (Time.time < _nextPath) return;
            _nextPath = Time.time + _repathInterval;
            if (State == MonsterState.Chase)
            {
                if (UnityEngine.AI.NavMesh.SamplePosition(_lastKnown, out UnityEngine.AI.NavMeshHit hit, 1.5f, _agent.areaMask)) _agent.SetDestination(hit.position);
                return;
            }
            if (_patrolPoints == null || _patrolPoints.Length == 0) { _agent.isStopped = true; return; }
            if (!_agent.pathPending && _agent.hasPath && _agent.remainingDistance < 0.5f) { _patrolIndex = (_patrolIndex + 1) % _patrolPoints.Length; State = MonsterState.Patrol; }
            _agent.SetDestination(_patrolPoints[_patrolIndex].position);
        }
    }
}
