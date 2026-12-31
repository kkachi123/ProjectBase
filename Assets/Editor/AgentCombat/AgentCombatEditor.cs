namespace ProjectRE.EditorTools
{
    using System.Collections.Generic;
    using UnityEditor;
    using UnityEditor.SceneManagement;
    using UnityEngine;

    /// <summary>편집할 캐릭터와 공격을 고르고 입력란, 미리보기, Scene Handle을 배치하는 창.</summary>
    public class AgentCombatEditor : EditorWindow
    {
        private readonly struct AttackEditorEntry
        {
            public readonly string Label;
            public readonly AgentAttackSO Asset;
            public readonly int HitIndex;
            /// <summary>사각형 타격을 쓰지 않는 공격은 비어 있다.</summary>
            public readonly AttackBoxOffsetMode? BoxOffsetMode;

            public AttackEditorEntry(string label, AgentAttackSO asset, int hitIndex,
                AttackBoxOffsetMode? boxOffsetMode)
            {
                Label = label;
                Asset = asset;
                HitIndex = hitIndex;
                BoxOffsetMode = boxOffsetMode;
            }
        }

        // 스크립트를 다시 컴파일해도 고른 대상과 공격을 유지한다.
        [SerializeField] private AgentController _target;
        [SerializeField] private int _selectedIndex;
        [SerializeField] private AgentAnimationPreview _preview = new();

        private readonly List<AttackEditorEntry> _attacks = new();
        private string[] _attackLabels;
        private AttackDraft _draft;
        private bool _isSceneHandleEnabled = true;

        [MenuItem("Window/Custom/Agent Combat Editor")]
        public static void ShowWindow()
        {
            GetWindow<AgentCombatEditor>("Agent Combat Editor");
        }

        public static void OpenWithTarget(AgentController controller)
        {
            AgentCombatEditor window = GetWindow<AgentCombatEditor>("Agent Combat Editor");
            window._target = controller;
            window.RefreshTarget();
            window.Show();
        }

        private void OnEnable()
        {
            SceneView.duringSceneGui += OnSceneGUI;
            Undo.undoRedoPerformed += OnUndoRedo;
            PrefabStage.prefabStageOpened += OnPrefabStageOpened;
            PrefabStage.prefabStageClosing += OnPrefabStageClosing;
            ConnectTarget();
        }

        private void OnDisable()
        {
            SceneView.duringSceneGui -= OnSceneGUI;
            Undo.undoRedoPerformed -= OnUndoRedo;
            PrefabStage.prefabStageOpened -= OnPrefabStageOpened;
            PrefabStage.prefabStageClosing -= OnPrefabStageClosing;
            _preview.Stop();
            _draft?.Dispose();
            _draft = null;
        }

        private void OnGUI()
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Target Setup", EditorStyles.boldLabel);

            EditorGUI.BeginChangeCheck();
            _target = (AgentController)EditorGUILayout.ObjectField(
                "Target Agent", _target, typeof(AgentController), true);
            if (EditorGUI.EndChangeCheck()) RefreshTarget();
            if (_target == null)
            {
                EditorGUILayout.HelpBox("Assign an AgentController to edit its attacks.", MessageType.Info);
                return;
            }

            DrawAttackEditor();
            DrawAnimationPreview();
            if (GUI.changed) SceneView.RepaintAll();
        }

        private void DrawAttackEditor()
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Data Management", EditorStyles.boldLabel);

            if (_attacks.Count == 0)
            {
                EditorGUILayout.HelpBox("This agent has no attacks assigned.", MessageType.Info);
                return;
            }

            EditorGUI.BeginChangeCheck();
            _selectedIndex = EditorGUILayout.Popup("Select Attack", _selectedIndex, _attackLabels);
            if (EditorGUI.EndChangeCheck()) SelectAttack();

            AttackEditorEntry entry = _attacks[_selectedIndex];
            using (new EditorGUI.DisabledScope(true))
                EditorGUILayout.ObjectField("Attack Strategy Asset", entry.Asset, typeof(AgentAttackSO), false);

            if (_draft == null || !_draft.HasAsset)
            {
                EditorGUILayout.HelpBox("The selected asset no longer exists. Select the target again.", MessageType.Info);
                return;
            }

            if (EditorApplication.isPlaying)
                EditorGUILayout.HelpBox("Editing source settings. Running attack copies update on the next Play session.", MessageType.Info);

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Load from SO")) _draft.Load();
                if (GUILayout.Button("Save to SO")) _draft.Save();
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Editing Values", EditorStyles.boldLabel);
            if (_draft.Hit != null) DrawHitFields(entry);
            AttackSettingsFields.Draw(_draft.Asset);
        }

        // 피해량은 모든 타격에, 범위는 사각형 타격에만 표시.
        private void DrawHitFields(AttackEditorEntry entry)
        {
            EditorGUILayout.PropertyField(_draft.Hit.FindPropertyRelative(nameof(AttackHitData.damage)), new GUIContent("Damage"));
            if (entry.BoxOffsetMode == null) return;

            BoxAttackRangeEditor.DrawFields(_draft.Hit);
            _isSceneHandleEnabled = EditorGUILayout.Toggle("Show Scene Handles", _isSceneHandleEnabled);
        }

        private void DrawAnimationPreview()
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Animation Preview", EditorStyles.boldLabel);

            // Prefab 파일은 화면에 없으므로 열어야 자세를 볼 수 있다.
            if (EditorUtility.IsPersistent(_target))
            {
                EditorGUILayout.HelpBox("Open the prefab to preview animations and edit the range in the Scene.", MessageType.Info);
                if (GUILayout.Button("Open Prefab"))
                    PrefabStageUtility.OpenPrefab(AssetDatabase.GetAssetPath(_target));
                return;
            }

            _preview.Draw();
        }

        // 새 대상을 고르면 공격과 클립 선택을 처음으로 되돌린다.
        private void RefreshTarget()
        {
            _selectedIndex = 0;
            _preview.ClearClip();
            ConnectTarget();
        }

        // 대상의 장착 공격과 Animator를 연결한다. 고른 공격과 클립은 유지한다.
        private void ConnectTarget()
        {
            if (_target != null) _target = PrefabStageTarget.ToOpened(_target);
            ConnectPreview();

            _attacks.Clear();
            if (_target != null && _target.TryGetComponent<IAttackLoadoutSource>(out var loadout))
                BuildAttackEntries(loadout);

            _attackLabels = _attacks.ConvertAll(entry => entry.Label).ToArray();
            // 컴파일 전에 장착 공격을 줄였으면 고른 번호가 목록을 벗어난다.
            if (_selectedIndex >= _attacks.Count) _selectedIndex = 0;
            SelectAttack();
        }

        private void ConnectPreview() =>
            _preview.SetAnimator(_target != null ? _target.GetComponentInChildren<Animator>() : null);

        private void OnPrefabStageOpened(PrefabStage stage)
        {
            if (_target != null) SwitchTarget(PrefabStageTarget.ToOpened(_target));
        }

        private void OnPrefabStageClosing(PrefabStage stage)
        {
            if (_target != null) SwitchTarget(PrefabStageTarget.ToAsset(_target, stage));
        }

        // 같은 캐릭터의 파일과 열린 Prefab 사이만 오가므로 고른 공격과 저장 전 입력은 유지한다.
        private void SwitchTarget(AgentController target)
        {
            if (target == _target) return;

            _target = target;
            ConnectPreview();
            Repaint();
        }

        // 장착 설정을 공통 편집 항목으로 변환. 타격이 없는 공격도 설정을 편집하도록 한 항목을 둔다.
        private void BuildAttackEntries(IAttackLoadoutSource loadout)
        {
            foreach (var (asset, label) in loadout.GetEquippedAttacks())
            {
                AttackBoxOffsetMode? boxOffsetMode = (asset as IAttackBoxSource)?.BoxOffsetMode;
                int count = Mathf.Max(1, asset.Hits.Count);
                for (int i = 0; i < count; i++)
                {
                    string entryLabel = count == 1 ? label : $"{label} / {i + 1}";
                    _attacks.Add(new AttackEditorEntry(entryLabel, asset, i, boxOffsetMode));
                }
            }
        }

        // 선택한 원본의 편집 버퍼 준비.
        private void SelectAttack()
        {
            _draft?.Dispose();
            _draft = _attacks.Count > 0 && _attacks[_selectedIndex].Asset != null
                ? new AttackDraft(_attacks[_selectedIndex].Asset, _attacks[_selectedIndex].HitIndex)
                : null;
            SceneView.RepaintAll();
        }

        // 다른 작업을 되돌릴 때 저장 전 입력이 사라지지 않게, 입력이 없을 때만 원본을 다시 읽는다.
        private void OnUndoRedo()
        {
            if (_draft == null || _draft.HasUnsavedInput) return;

            _draft.Load();
            Repaint();
            SceneView.RepaintAll();
        }

        private void OnSceneGUI(SceneView sceneView)
        {
            if (!_isSceneHandleEnabled || _target == null || _draft?.Hit == null) return;
            if (EditorUtility.IsPersistent(_target)) return;
            if (_attacks[_selectedIndex].BoxOffsetMode is not { } boxOffsetMode) return;

            if (BoxAttackRangeEditor.DrawSceneHandles(_target.transform, boxOffsetMode, _draft.Hit))
            {
                Repaint();
                sceneView.Repaint();
            }
        }
    }
}
