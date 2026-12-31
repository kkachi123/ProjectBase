namespace ProjectRE.EditorTools
{
    using System.Linq;
    using UnityEditor;
    using UnityEditor.SceneManagement;
    using UnityEngine;
    using UnityEngine.SceneManagement;

    // 고정 맵 Scene을 연 상태에서 Play하면 Title부터 실행하고 Run을 바로 시작해 열린 맵으로 진입시킨다.
    // 입장 위치는 선택한 MapEntryPoint, 없으면 MapRoot._entryPoints의 첫 항목을 쓴다.
    // 능력은 EditorStartAbilities 설정을 따르고 나머지는 빈 월드 상태로 시작하며, 저장을 꺼서 이어하기 저장 파일을 바꾸지 않는다.
    [InitializeOnLoad]
    public static class FixedMapPlayModeStarter
    {
        private const string MenuPath = "Tools/Fixed Map/Play From Open Map";
        private const string EnabledKey = "ProjectRE.FixedMap.PlayFromOpenMap";
        private const string TitleScenePath = "Assets/Scenes/Build/Title.unity";
        private const string PendingScenePathKey = "ProjectRE.FixedMap.PendingScenePath";
        private const string PendingEntryKey = "ProjectRE.FixedMap.PendingEntry";

        static FixedMapPlayModeStarter()
        {
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        }

        private static bool Enabled
        {
            get => EditorPrefs.GetBool(EnabledKey, true);
            set => EditorPrefs.SetBool(EnabledKey, value);
        }

        [MenuItem(MenuPath)]
        private static void Toggle() => Enabled = !Enabled;

        [MenuItem(MenuPath, true)]
        private static bool ToggleValidate()
        {
            Menu.SetChecked(MenuPath, Enabled);
            return true;
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange change)
        {
            switch (change)
            {
                case PlayModeStateChange.ExitingEditMode:
                    PrepareStart();
                    break;
                case PlayModeStateChange.EnteredPlayMode:
                    if (!string.IsNullOrEmpty(SessionState.GetString(PendingScenePathKey, string.Empty)))
                        EditorApplication.update += StartPendingRun;
                    break;
                case PlayModeStateChange.EnteredEditMode:
                    // 일반 Scene의 Play에 영향이 없도록 실행이 끝나면 시작 Scene 지정을 해제한다.
                    EditorSceneManager.playModeStartScene = null;
                    UnlistedMapSceneLoader.Disable();
                    ClearPending();
                    break;
            }
        }

        private static void PrepareStart()
        {
            EditorSceneManager.playModeStartScene = null;
            ClearPending();
            if (!Enabled) return;

            Scene scene = SceneManager.GetActiveScene();
            MapRoot mapRoot = FindMapRoot(scene);
            if (mapRoot == null) return;

            string entryId = ResolveEntryId(mapRoot);
            if (string.IsNullOrEmpty(entryId))
            {
                Debug.LogWarning($"[FixedMapPlayModeStarter] '{scene.name}' has no MapEntryPoint in MapRoot. Playing the open scene as is.");
                return;
            }

            // 맵은 Play 중 디스크에서 다시 로드되므로 저장하지 않은 변경은 반영되지 않는다.
            if (scene.isDirty && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                EditorApplication.isPlaying = false;
                return;
            }

            SceneAsset titleScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(TitleScenePath);
            if (titleScene == null)
            {
                Debug.LogError($"[FixedMapPlayModeStarter] Title scene is missing: {TitleScenePath}");
                return;
            }

            EditorSceneManager.playModeStartScene = titleScene;
            SessionState.SetString(PendingScenePathKey, scene.path);
            SessionState.SetString(PendingEntryKey, entryId);
        }

        // Title의 Managers 초기화가 끝난 뒤 Run을 시작한다.
        private static void StartPendingRun()
        {
            if (!EditorApplication.isPlaying)
            {
                EditorApplication.update -= StartPendingRun;
                return;
            }

            Managers managers = Managers.Instance;
            if (managers == null || managers.SceneFlow == null || managers.AdventureRun == null) return;
            if (managers.SceneFlow.State != SceneFlowManager.SceneFlowState.Title) return;

            EditorApplication.update -= StartPendingRun;
            string scenePath = SessionState.GetString(PendingScenePathKey, string.Empty);
            string sceneName = System.IO.Path.GetFileNameWithoutExtension(scenePath);
            string entryId = SessionState.GetString(PendingEntryKey, string.Empty);
            ClearPending();

            // 디자인 확인용 맵처럼 빌드 목록에 없는 Scene도 에디터에서는 실행할 수 있게 한다.
            // Play 중에는 Unity가 열린 Scene을 빌드 목록에 임시로 넣으므로 Build Settings를 직접 확인한다.
            if (!EditorBuildSettings.scenes.Any(scene => scene.path == scenePath))
                UnlistedMapSceneLoader.Enable(scenePath);

            managers.Save.Disable();
            EditorStartAbilities.Apply(managers.World);
            managers.AdventureRun.SetStartMap(sceneName, entryId);
            managers.SceneFlow.StartGame();
            Debug.Log($"[FixedMapPlayModeStarter] Starting run at {sceneName}/{entryId}.");
        }

        private static MapRoot FindMapRoot(Scene scene)
        {
            if (!scene.IsValid()) return null;

            foreach (GameObject root in scene.GetRootGameObjects())
            {
                if (root.TryGetComponent(out MapRoot mapRoot))
                    return mapRoot;
            }

            return null;
        }

        private static string ResolveEntryId(MapRoot mapRoot)
        {
            SerializedProperty entries = new SerializedObject(mapRoot).FindProperty("_entryPoints");
            string firstId = null;
            MapEntryPoint selected = Selection.activeGameObject != null ? Selection.activeGameObject.GetComponent<MapEntryPoint>() : null;

            for (int i = 0; i < entries.arraySize; i++)
            {
                MapEntryPoint entry = entries.GetArrayElementAtIndex(i).objectReferenceValue as MapEntryPoint;
                if (entry == null || string.IsNullOrEmpty(entry.Id)) continue;
                if (entry == selected) return entry.Id;
                firstId ??= entry.Id;
            }

            return firstId;
        }

        private static void ClearPending()
        {
            SessionState.EraseString(PendingScenePathKey);
            SessionState.EraseString(PendingEntryKey);
        }
    }
}
