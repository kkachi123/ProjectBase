namespace ProjectRE
{
    using System.Collections;
    using UnityEngine;
    using UnityEngine.SceneManagement;

    public class AdventureRunManager : MonoBehaviour
    {
        [SerializeField] private PlayerSpawnManager _playerSpawnManager;
        [SerializeField] private string _startMapScene = "Forest_F1";
        [SerializeField] private string _startEntryId = "GameStart";
        [SerializeField] private float _travelFadeTime = 0.3f;
        [Tooltip("가시에서 복귀해 화면이 다 밝아진 뒤 입력을 더 막는 시간(초)입니다.")]
        [SerializeField, Min(0f)] private float _hazardInputLockTime = 0.2f;
        [Tooltip("맵 이동·가시 복귀·리스폰으로 도착한 뒤 일반 적이 Player를 감지하지 않는 시간(초)입니다. Player가 공격하면 바로 끝납니다.")]
        [SerializeField, Min(0f)] private float _arrivalGraceTime = 1.5f;

        public enum RunState
        {
            None,
            Starting,
            Playing,
            Completed,
        }

        public RunState State { get; private set; } = RunState.None;
        public bool IsTraveling { get; private set; }
        // 도착 직후라 일반 적이 Player를 감지하지 않아야 하는지 나타낸다.
        public bool IsArrivalGraceActive => _arrivalGrace.IsActive;

        private Scene _playScene;
        private MapEntryService _mapEntry;
        private RunPlayerSpawner _playerSpawner;
        private MapTravelFlow _travelFlow;
        private RespawnFlow _respawnFlow;
        private HazardReturnFlow _hazardReturnFlow;
        private ArrivalGrace _arrivalGrace;

        // 상주 Manager 참조가 모두 준비된 뒤 Run 절차 객체를 조립한다.
        private void Start()
        {
            Managers managers = Managers.Instance;
            var transition = new ScreenTransition(managers.Game, managers.UI.Overlay, _travelFadeTime);
            _mapEntry = new MapEntryService(managers.MapScene, managers.Camera, managers.World);
            _playerSpawner = new RunPlayerSpawner(_playerSpawnManager, managers.Camera);
            _travelFlow = new MapTravelFlow(transition, _mapEntry, _playerSpawnManager, managers.Camera);
            _respawnFlow = new RespawnFlow(transition, _mapEntry, _playerSpawnManager, _playerSpawner);
            _hazardReturnFlow = new HazardReturnFlow(transition, _mapEntry, _playerSpawnManager, managers.Camera,
                managers.Player, _hazardInputLockTime);
            _arrivalGrace = new ArrivalGrace(managers.Player, _arrivalGraceTime);
        }

        // 다음 Run의 시작 맵과 입장 위치를 바꾼다. 에디터에서 연 맵 Scene으로 바로 시작할 때 사용한다.
        public void SetStartMap(string sceneName, string entryId)
        {
            _startMapScene = sceneName;
            _startEntryId = entryId;
        }

        // 체크포인트(없으면 시작 맵) Scene 로드·Player 생성 후 최초 상태 진입을 확인하고 플레이 시작.
        public IEnumerator StartRun()
        {
            if (State == RunState.Starting || State == RunState.Playing) yield break;

            State = RunState.Starting;
            _arrivalGrace.BeginArrival();
            _playScene = SceneManager.GetActiveScene();

            (string sceneName, string entryId) = ResolveStartPoint();
            yield return _mapEntry.Enter(sceneName, entryId);
            yield return _playerSpawner.Spawn(_mapEntry.EntryPosition, _playScene);

            Managers.Instance.Game.Reset();
            State = RunState.Playing;
            _arrivalGrace.CompleteArrival();
        }

        // 플레이 중 다른 맵 Scene의 입장 위치로 이동한다. 이동 중이거나 플레이 중이 아니면 무시한다.
        public bool TravelTo(string sceneName, string entryId)
        {
            if (State != RunState.Playing || IsTraveling) return false;

            StartCoroutine(RunTravelFlow(_travelFlow.Travel(sceneName, entryId)));
            return true;
        }

        // 가시에 닿으면 돌아올 현재 맵의 위치를 바꾼다.
        public void SetHazardReturn(Vector3 position) => _mapEntry.HazardReturnPosition = position;

        // 가시에 닿은 Player를 복귀 지점으로 옮긴다. 이동 중이거나 플레이 중이 아니면 무시한다.
        public void ReturnFromHazard()
        {
            if (State != RunState.Playing || IsTraveling) return;

            StartCoroutine(RunTravelFlow(_hazardReturnFlow.Return()));
        }

        // Player 사망 완료 시 호출된다. 마지막 체크포인트에서 다시 시작하며, 엔딩이 뜬 뒤에는 무시한다.
        public void FailRun()
        {
            if (State != RunState.Playing || IsTraveling) return;

            (string sceneName, string entryId) = ResolveStartPoint();
            StartCoroutine(RunTravelFlow(_respawnFlow.Respawn(sceneName, entryId, _playScene)));
        }

        // 이동·가시 복귀·리스폰이 겹치지 않게 절차가 끝날 때까지 이동 중으로 표시하고, 도착하면 감지 유예를 시작한다.
        private IEnumerator RunTravelFlow(IEnumerator flow)
        {
            IsTraveling = true;
            _arrivalGrace.BeginArrival();
            yield return flow;
            IsTraveling = false;
            _arrivalGrace.CompleteArrival();
        }

        // Run을 마치고 엔딩을 보여 준다. 리스폰이나 이동이 먼저 시작됐으면 무시한다.
        public void EndRun()
        {
            if (State != RunState.Playing || IsTraveling) return;

            State = RunState.Completed;
            Managers.Instance.UI.InGameUI.Ending.Show(ReturnToTitleAfterRun);
        }

        // Run 시작·리스폰 위치. 월드 상태의 체크포인트, 없으면 시작 맵 입장 위치를 쓴다.
        private (string SceneName, string EntryId) ResolveStartPoint()
        {
            WorldState world = Managers.Instance.World;
            return string.IsNullOrEmpty(world.CheckpointScene)
                ? (_startMapScene, _startEntryId)
                : (world.CheckpointScene, world.CheckpointEntryId);
        }

        private void ReturnToTitleAfterRun()
        {
            ClearRunObjects();
            Managers.Instance.SceneFlow.GoToTitle();
        }

        public void ClearRun()
        {
            ClearRunObjects();
            State = RunState.None;
        }

        private void ClearRunObjects()
        {
            StopAllCoroutines();
            IsTraveling = false;
            _playerSpawnManager.ClearCurrentPlayer();
            Managers.Instance.MapScene.Clear();
        }
    }
}
