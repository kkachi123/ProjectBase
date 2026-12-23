namespace ProjectRE
{
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AdventureRunManager : MonoBehaviour
{
    [SerializeField] private PlayerSpawnManager _playerSpawnManager;
    [SerializeField] private NotifyDialogue _notifyDialogue;
    [SerializeField] private string _startMapScene = "Forest_F1";
    [SerializeField] private string _startEntryId = "GameStart";
    [SerializeField] private float _travelFadeTime = 0.3f;
    [Tooltip("가시에서 복귀해 화면이 다 밝아진 뒤 입력을 더 막는 시간(초)입니다.")]
    [SerializeField, Min(0f)] private float _hazardInputLockTime = 0.2f;
    [Tooltip("켜면 사망 시 마지막 체크포인트에서 다시 시작하고, 끄면 게임 오버 후 Title로 돌아간다.")]
    [SerializeField] private bool _respawnOnDeath = true;

    public enum RunState
    {
        None,
        Starting,
        Playing,
        Completed,
        Failed,
    }

    public RunState State { get; private set; } = RunState.None;
    public bool IsTraveling { get; private set; }

    private Scene _playScene;
    private MapEntryService _mapEntry;
    private RunPlayerSpawner _playerSpawner;
    private MapTravelFlow _travelFlow;
    private RespawnFlow _respawnFlow;
    private HazardReturnFlow _hazardReturnFlow;

    // 상주 Manager 참조가 모두 준비된 뒤 Run 절차 객체를 조립한다.
    private void Start()
    {
        Managers managers = Managers.Instance;
        var transition = new ScreenTransition(managers.Game, managers.UI.Overlay, _travelFadeTime);
        _mapEntry = new MapEntryService(managers.MapScene, managers.Camera);
        _playerSpawner = new RunPlayerSpawner(_playerSpawnManager, managers.Camera);
        _travelFlow = new MapTravelFlow(transition, _mapEntry, _playerSpawnManager, managers.Camera);
        _respawnFlow = new RespawnFlow(transition, _mapEntry, _playerSpawnManager, _playerSpawner);
        _hazardReturnFlow = new HazardReturnFlow(transition, _mapEntry, _playerSpawnManager, managers.Camera,
            managers.Player, _hazardInputLockTime);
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

        // Global Light가 맵과 함께 Unload되지 않도록 Play 씬이 Active인 동안 준비한다.
        PrepareLighting();
        _playScene = SceneManager.GetActiveScene();

        (string sceneName, string entryId) = ResolveStartPoint();
        yield return _mapEntry.Enter(sceneName, entryId);
        yield return _playerSpawner.Spawn(_mapEntry.EntryPosition, _playScene);

        _notifyDialogue.RegisterDialogue(Managers.Instance.UI.InGameUI.Dialogue);

        Managers.Instance.Game.Reset();
        State = RunState.Playing;
    }

    private void PrepareLighting() => Managers.Instance.Lighting.PrepareRunLighting();

    // 플레이 중 다른 맵 Scene의 입장 위치로 이동한다. 이동 중이거나 플레이 중이 아니면 무시한다.
    public bool TravelTo(string sceneName, string entryId)
    {
        if (State != RunState.Playing || IsTraveling) return false;

        StartCoroutine(TravelRoutine(sceneName, entryId));
        return true;
    }

    private IEnumerator TravelRoutine(string sceneName, string entryId)
    {
        IsTraveling = true;
        yield return _travelFlow.Travel(sceneName, entryId);
        IsTraveling = false;
    }

    // 가시에 닿으면 돌아올 현재 맵의 위치를 바꾼다.
    public void SetHazardReturn(Vector3 position) => _mapEntry.HazardReturnPosition = position;

    // 가시에 닿은 Player를 복귀 지점으로 옮긴다. 이동 중이거나 플레이 중이 아니면 무시한다.
    public void ReturnFromHazard()
    {
        if (State != RunState.Playing || IsTraveling) return;

        StartCoroutine(HazardReturnRoutine());
    }

    private IEnumerator HazardReturnRoutine()
    {
        IsTraveling = true;
        yield return _hazardReturnFlow.Return();
        IsTraveling = false;
    }

    public void EndRun()
    {
        FinishRun(RunState.Completed, null, ShowEnding);
    }

    private bool ShowEnding(Action onFinished)
    {
        Managers.Instance.UI.InGameUI.Ending.Show(onFinished);
        return true;
    }

    // Player 사망 완료 시 호출된다. 리스폰을 사용하면 마지막 체크포인트에서 다시 시작한다.
    public void FailRun()
    {
        if (_respawnOnDeath && State == RunState.Playing && !IsTraveling)
        {
            StartCoroutine(RespawnRoutine());
            return;
        }

        FinishRun(RunState.Failed, Managers.Instance.Game.TriggerGameOver, _notifyDialogue.PlayGameOver);
    }

    private IEnumerator RespawnRoutine()
    {
        IsTraveling = true;
        (string sceneName, string entryId) = ResolveStartPoint();
        yield return _respawnFlow.Respawn(sceneName, entryId, _playScene);
        IsTraveling = false;
    }

    // Run 시작·리스폰 위치. 월드 상태의 체크포인트, 없으면 시작 맵 입장 위치를 쓴다.
    private (string SceneName, string EntryId) ResolveStartPoint()
    {
        WorldState world = Managers.Instance.World;
        return string.IsNullOrEmpty(world.CheckpointScene)
            ? (_startMapScene, _startEntryId)
            : (world.CheckpointScene, world.CheckpointEntryId);
    }

    private void FinishRun(RunState resultState, Action beforeMessage, Func<Action, bool> playMessage)
    {
        if (State != RunState.Playing) return;

        State = resultState;
        beforeMessage?.Invoke();

        // 메시지 재생이 끝나면 Title로 돌아간다. 다른 대화가 열려 있어 재생하지 못하면 바로 돌아간다.
        if (!playMessage(ReturnToTitleAfterRun))
            ReturnToTitleAfterRun();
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
        _notifyDialogue.UnregisterDialogue();
        _playerSpawnManager.ClearCurrentPlayer();
        Managers.Instance.MapScene.Clear();
    }
}
}
