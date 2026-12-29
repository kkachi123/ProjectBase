using System.Collections.Generic;
using ProjectRE;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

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

    private AgentController _target;
    private Animator _animator;
    private readonly List<AttackEditorEntry> _attacks = new();
    private string[] _attackLabels;
    private int _selectedIndex;
    private SerializedObject _draft;
    private SerializedProperty _attackData;

    private AnimationClip _currentClip;
    private float _animationTime;
    private bool _isPreviewing;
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
        Undo.undoRedoPerformed += LoadFromSO;
        PrefabStage.prefabStageOpened += OnPrefabStageOpened;
        PrefabStage.prefabStageClosing += OnPrefabStageClosing;
    }

    private void OnDisable()
    {
        SceneView.duringSceneGui -= OnSceneGUI;
        Undo.undoRedoPerformed -= LoadFromSO;
        PrefabStage.prefabStageOpened -= OnPrefabStageOpened;
        PrefabStage.prefabStageClosing -= OnPrefabStageClosing;
        StopAnimationMode();
        _draft?.Dispose();
        _draft = null;
        _attackData = null;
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

        if (EditorApplication.isPlaying)
            EditorGUILayout.HelpBox("Editing source settings. Running attack copies update on the next Play session.", MessageType.Info);

        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("Load from SO")) LoadFromSO();
            if (GUILayout.Button("Save to SO")) SaveToSO();
        }

        if (_draft == null || _draft.targetObject == null)
        {
            EditorGUILayout.HelpBox("The selected asset no longer exists. Select the target again.", MessageType.Info);
            return;
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Editing Values", EditorStyles.boldLabel);
        if (_attackData != null) DrawHitFields(entry);
        AttackSettingsFields.Draw(_draft);
    }

    // 피해량은 모든 타격에, 범위는 사각형 타격에만 표시.
    private void DrawHitFields(AttackEditorEntry entry)
    {
        EditorGUILayout.PropertyField(_attackData.FindPropertyRelative(nameof(AttackHitData.damage)), new GUIContent("Damage"));
        if (entry.BoxOffsetMode == null) return;

        BoxAttackRangeEditor.DrawFields(_attackData);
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

        if (_animator != null && _animator.runtimeAnimatorController != null)
        {
            AnimationClip[] clips = _animator.runtimeAnimatorController.animationClips;
            if (clips.Length > 0)
            {
                string[] clipNames = new string[clips.Length];
                int currentClipIndex = -1;

                for (int i = 0; i < clips.Length; i++)
                {
                    clipNames[i] = clips[i].name;
                    if (clips[i] == _currentClip) currentClipIndex = i;
                }

                EditorGUI.BeginChangeCheck();
                int newIndex = EditorGUILayout.Popup("Select Clip", currentClipIndex, clipNames);
                if (EditorGUI.EndChangeCheck() && newIndex >= 0)
                {
                    _currentClip = clips[newIndex];
                    _animationTime = 0f;
                }
            }
        }

        _currentClip = (AnimationClip)EditorGUILayout.ObjectField("Clip Asset", _currentClip, typeof(AnimationClip), false);

        EditorGUI.BeginChangeCheck();
        _animationTime = EditorGUILayout.Slider("Timeline", _animationTime, 0f, 1f);
        if (EditorGUI.EndChangeCheck()) SampleAnimation();
        if (GUILayout.Button("Reset Pose / Stop Mode")) StopAnimationMode();
    }

    // 대상 변경 시 장착 공격과 애니메이션 조회.
    private void RefreshTarget()
    {
        StopAnimationMode();
        if (_target != null) _target = PrefabStageTarget.ToOpened(_target);
        _animator = _target != null ? _target.GetComponentInChildren<Animator>() : null;
        _currentClip = null;
        _animationTime = 0f;
        _attacks.Clear();

        if (_target != null && _target.TryGetComponent<IAttackLoadoutSource>(out var loadout))
            BuildAttackEntries(loadout);

        _attackLabels = _attacks.ConvertAll(entry => entry.Label).ToArray();
        _selectedIndex = 0;
        SelectAttack();
    }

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

        StopAnimationMode();
        _target = target;
        _animator = target.GetComponentInChildren<Animator>();
        Repaint();
    }

    // 장착 설정을 공통 편집 항목으로 변환. 타격이 없는 공격도 설정을 편집하도록 한 항목을 둔다.
    private void BuildAttackEntries(IAttackLoadoutSource loadout)
    {
        foreach (var (asset, label) in loadout.GetEquippedAttacks())
        {
            if (asset == null) continue;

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
            ? new SerializedObject(_attacks[_selectedIndex].Asset)
            : null;
        LoadFromSO();
    }

    // 저장값을 다시 읽어 입력란과 Scene 표시 동기화.
    private void LoadFromSO()
    {
        _attackData = null;
        if (_draft != null && _draft.targetObject != null)
        {
            _draft.Update();
            var hits = _draft.FindProperty(AgentAttackSO.HitsPropertyPath);
            int index = _attacks[_selectedIndex].HitIndex;
            if (index < hits.arraySize)
                _attackData = hits.GetArrayElementAtIndex(index);
        }

        Repaint();
        SceneView.RepaintAll();
    }

    // 한 번의 저장을 하나의 Undo 단계로 기록.
    private void SaveToSO()
    {
        if (_draft == null || _draft.targetObject == null || !_draft.hasModifiedProperties) return;

        Undo.IncrementCurrentGroup();
        Undo.SetCurrentGroupName("Save Attack Settings");
        if (_draft.ApplyModifiedProperties())
            AssetDatabase.SaveAssetIfDirty(_draft.targetObject);
        LoadFromSO();
    }

    private void SampleAnimation()
    {
        if (_animator == null || _currentClip == null || _target == null) return;

        if (!_isPreviewing)
        {
            if (AnimationMode.InAnimationMode()) return;

            AnimationMode.StartAnimationMode();
            _isPreviewing = true;
        }

        AnimationMode.BeginSampling();
        AnimationMode.SampleAnimationClip(_animator.gameObject, _currentClip, _animationTime * _currentClip.length);
        AnimationMode.EndSampling();

        EditorApplication.QueuePlayerLoopUpdate();
        SceneView.RepaintAll();
    }

    private void StopAnimationMode()
    {
        if (!_isPreviewing) return;

        if (AnimationMode.InAnimationMode())
            AnimationMode.StopAnimationMode();

        _isPreviewing = false;
        SceneView.RepaintAll();
    }

    private void OnSceneGUI(SceneView sceneView)
    {
        if (!_isSceneHandleEnabled || _target == null || _attackData == null) return;
        if (EditorUtility.IsPersistent(_target)) return;
        if (_attacks[_selectedIndex].BoxOffsetMode is not { } boxOffsetMode) return;

        if (BoxAttackRangeEditor.DrawSceneHandles(_target.transform, boxOffsetMode, _attackData))
        {
            Repaint();
            sceneView.Repaint();
        }
    }
}
