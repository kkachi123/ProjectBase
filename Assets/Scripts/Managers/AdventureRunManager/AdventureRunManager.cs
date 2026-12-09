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
    [SerializeField] private string _startMapScene = "Map_Start";
    [SerializeField] private string _startEntryId = "Start";
    [SerializeField] private float _travelFadeTime = 0.3f;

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

    private string _mapError;
    private Vector3 _entryPosition;

    // 시작 맵 Scene 로드·Player 생성 후 최초 상태 진입을 확인하고 플레이 시작.
    public IEnumerator StartRun()
    {
        if (State == RunState.Starting || State == RunState.Playing) yield break;

        State = RunState.Starting;

        // Global Light가 맵과 함께 Unload되지 않도록 Play 씬이 Active인 동안 준비한다.
        PrepareLighting();
        Scene playScene = SceneManager.GetActiveScene();

        yield return EnterMap(_startMapScene, _startEntryId);
        if (_mapError != null)
        {
            FailStartRun(_mapError);
            yield break;
        }

        if (_playerSpawnManager == null)
        {
            FailStartRun("PlayerSpawnManager is missing.");
            yield break;
        }

        PlayerController player = _playerSpawnManager.Spawn(_entryPosition);
        if (player == null)
        {
            FailStartRun("Failed to spawn Player.");
            yield break;
        }

        // 맵 교체 시 함께 Unload되지 않도록 Player를 Play 씬에 둔다.
        if (player.transform.parent == null)
            SceneManager.MoveGameObjectToScene(player.gameObject, playScene);

        // 생성 프레임의 Awake 이후 다음 프레임에서 Start 완료 확인.
        yield return null;
        if (player == null || !player.isActiveAndEnabled || !player.IsReady)
        {
            FailStartRun("Player initialization did not complete.");
            yield break;
        }

        _playerSpawnManager.RegisterCurrentPlayer();
        _notifyDialogue?.RegisterDialogue(Managers.Instance.UI.InGameUI?.Dialogue);
        Managers.Instance.Camera?.BindTarget(player.transform);

        Managers.Instance.Game.Reset();
        State = RunState.Playing;
    }

    // 플레이 중 다른 맵 Scene의 입장 위치로 이동한다. 이동 중이거나 플레이 중이 아니면 무시한다.
    public bool TravelTo(string sceneName, string entryId)
    {
        if (State != RunState.Playing || IsTraveling) return false;

        StartCoroutine(TravelRoutine(sceneName, entryId));
        return true;
    }

    // 페이드 → 정지 → 맵 교체 → Player 배치·카메라 이동 → 재개 → 페이드 해제.
    private IEnumerator TravelRoutine(string sceneName, string entryId)
    {
        IsTraveling = true;
        GameManager game = Managers.Instance.Game;
        UIOverlayController overlay = Managers.Instance.UI.Overlay;

        game.Pause();
        overlay.FadeIn(_travelFadeTime);
        yield return new WaitForSecondsRealtime(_travelFadeTime);

        MapRoot previousMap = Managers.Instance.MapScene.CurrentMap;
        yield return EnterMap(sceneName, entryId);
        if (_mapError != null)
        {
            IsTraveling = false;
            Debug.LogError($"[AdventureRunManager] {_mapError}");
            // 맵이 바뀌지 않았으면(잘못된 Scene 이름) 계속 진행하고, 맵이 교체·해제됐으면 Run을 끝낸다.
            if (previousMap != null && Managers.Instance.MapScene.CurrentMap == previousMap)
            {
                game.Resume();
                overlay.FadeOut(_travelFadeTime);
                yield break;
            }

            State = RunState.Failed;
            ReturnToTitleAfterRun();
            yield break;
        }

        _playerSpawnManager.MoveCurrentPlayer(_entryPosition);
        Managers.Instance.Camera?.ResetCameraPosition(_entryPosition);

        game.Resume();
        overlay.FadeOut(_travelFadeTime);
        IsTraveling = false;
    }

    // 맵 Scene을 교체하고 입장 위치를 _entryPosition에 둔다. 실패하면 _mapError에 사유를 남긴다.
    private IEnumerator EnterMap(string sceneName, string entryId)
    {
        _mapError = null;
        MapSceneLoader loader = Managers.Instance.MapScene;
        if (loader == null)
        {
            _mapError = "MapSceneLoader is missing.";
            yield break;
        }

        yield return loader.Load(sceneName);
        if (loader.Error != null)
        {
            _mapError = loader.Error;
            yield break;
        }

        if (!loader.CurrentMap.TryGetEntry(entryId, out _entryPosition))
        {
            _mapError = $"Entry point '{entryId}' is missing in '{sceneName}'.";
            yield break;
        }

        Managers.Instance.Camera?.SetBounds(loader.CurrentMap.CameraBounds);
    }

    // 시작 실패 시 부분 생성물 정리. Title 복귀는 현재 씬 전환에서 처리.
    private void FailStartRun(string message)
    {
        Debug.LogError($"[AdventureRunManager] {message}");
        ClearRunObjects();
        State = RunState.Failed;
    }

    private void PrepareLighting()
    {
        LightingManager lighting = Managers.Instance.Lighting;
        if (lighting == null)
            lighting = FindFirstObjectByType<LightingManager>();

        if (lighting == null)
            lighting = new GameObject("LightingManager").AddComponent<LightingManager>();

        lighting.PrepareRunLighting();
    }

    public void EndRun()
    {
        Func<Action, bool> action = _notifyDialogue != null ? _notifyDialogue.PlayClear : null;
        FinishRun(RunState.Completed, null, action);
    }

    public void FailRun()
    {
        Func<Action, bool> action = _notifyDialogue != null ? _notifyDialogue.PlayGameOver : null;
        FinishRun(RunState.Failed, Managers.Instance.Game.TriggerGameOver, action);
    }

    private void FinishRun(RunState resultState, Action beforeMessage, Func<Action, bool> playMessage)
    {
        if (State != RunState.Playing) return;

        State = resultState;
        beforeMessage?.Invoke();

        // 메시지 재생 후, 타이틀로 돌아가기
        if (playMessage != null && playMessage(ReturnToTitleAfterRun))
            return;

        // 메시지 재생이 없을 시 바로 타이틀로 돌아가기
        ReturnToTitleAfterRun();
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
        _notifyDialogue?.UnregisterDialogue();
        _playerSpawnManager?.ClearCurrentPlayer();
        Managers.Instance.MapScene?.Clear();
    }

    private void ReturnToTitleAfterRun()
    {
        ClearRunObjects();
        Managers.Instance.SceneFlow.GoToTitle();
    }
}
}
