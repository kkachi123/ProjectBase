using System.Collections.Generic;
using ProjectRE;
using UnityEditor;
using UnityEngine;

public class AgentCombatEditor : EditorWindow
{
    private readonly struct AttackEditorEntry
    {
        public readonly string Label;
        public readonly ScriptableObject Asset;
        public readonly string DataPath;
        public readonly IAttackRangeEditor RangeEditor;
        public readonly bool EditStamina;

        public AttackEditorEntry(string label, ScriptableObject asset, string dataPath,
            IAttackRangeEditor rangeEditor, bool editStamina = false)
        {
            Label = label;
            Asset = asset;
            DataPath = dataPath;
            RangeEditor = rangeEditor;
            EditStamina = editStamina;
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
    }

    private void OnDisable()
    {
        SceneView.duringSceneGui -= OnSceneGUI;
        Undo.undoRedoPerformed -= LoadFromSO;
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
            EditorGUILayout.HelpBox("Assign an AgentController to edit its attack ranges.", MessageType.Info);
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
            EditorGUILayout.HelpBox("This agent has no supported melee attack assets assigned.", MessageType.Info);
            return;
        }

        EditorGUI.BeginChangeCheck();
        _selectedIndex = EditorGUILayout.Popup("Select Attack", _selectedIndex, _attackLabels);
        if (EditorGUI.EndChangeCheck()) SelectAttack();

        AttackEditorEntry entry = _attacks[_selectedIndex];
        using (new EditorGUI.DisabledScope(true))
            EditorGUILayout.ObjectField("Attack Strategy Asset", entry.Asset, typeof(ScriptableObject), false);

        if (EditorApplication.isPlaying)
            EditorGUILayout.HelpBox("Editing source settings. Running attack copies update on the next Play session.", MessageType.Info);

        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("Load from SO")) LoadFromSO();
            if (GUILayout.Button("Save to SO")) SaveToSO();
        }

        if (_attackData == null)
        {
            EditorGUILayout.HelpBox("The selected asset no longer has this attack entry. Select the target again.", MessageType.Info);
            return;
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Editing Values", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(_attackData.FindPropertyRelative(nameof(AttackData.damage)), new GUIContent("Damage"));
        if (entry.EditStamina)
            EditorGUILayout.PropertyField(_attackData.FindPropertyRelative(nameof(AttackData.usedStamina)), new GUIContent("Used Stamina"));

        entry.RangeEditor.DrawFields(_attackData);
        _isSceneHandleEnabled = EditorGUILayout.Toggle("Show Scene Handles", _isSceneHandleEnabled);
    }

    private void DrawAnimationPreview()
    {
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Animation Preview", EditorStyles.boldLabel);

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

    // 대상 변경 시 장착 공격과 사각형 편집에 필요한 참조 확보.
    private void RefreshTarget()
    {
        StopAnimationMode();
        _animator = _target != null ? _target.GetComponentInChildren<Animator>() : null;
        _currentClip = null;
        _animationTime = 0f;
        _attacks.Clear();

        if (_target != null && _target.TryGetComponent(out AgentMeleeHitHandler2D hitHandler))
            BuildAttackEntries(new MeleeAttackRangeEditor(hitHandler));

        _attackLabels = _attacks.ConvertAll(entry => entry.Label).ToArray();
        _selectedIndex = 0;
        SelectAttack();
    }

    // 장착 설정을 공통 편집 항목으로 변환.
    private void BuildAttackEntries(IAttackRangeEditor rangeEditor)
    {
        switch (_target)
        {
            case PlayerController player:
                foreach (PlayerAttackHandler.AttackDefinition definition in player.AttackHandler.AttackDefinitions)
                {
                    PlayerAttackSO attack = definition.Attack;
                    if (attack == null) continue;

                    for (int i = 0; i < attack.Attacks.Count; i++)
                        _attacks.Add(new AttackEditorEntry(
                            $"{definition.Role} / {i + 1}", attack, $"_attacks.Array.data[{i}]", rangeEditor, editStamina: true));
                }
                break;

            case MonsterController monster:
                foreach (MonsterAttackHandler.AttackDefinition definition in monster.AttackHandler.AttackDefinitions)
                {
                    MonsterAttackSO attack = definition.Attack;
                    if (attack != null)
                        _attacks.Add(new AttackEditorEntry(attack.name, attack, nameof(MonsterAttackSO.Data), rangeEditor));
                }
                break;

            case DemonSlimeController boss:
                using (var serializedBoss = new SerializedObject(boss))
                {
                    SerializedProperty definitions = serializedBoss.FindProperty("_attack._attackDefinitions");
                    for (int i = 0; i < definitions.arraySize; i++)
                    {
                        var attack = definitions.GetArrayElementAtIndex(i).FindPropertyRelative("Attack").objectReferenceValue
                            as DemonSlimeAttackSO;
                        if (attack == null) continue;

                        string label = attack is DemonSlimeJumpAttackSO ? $"{attack.name} (Landing Origin)" : attack.name;
                        _attacks.Add(new AttackEditorEntry(label, attack, "_hit", rangeEditor));
                    }
                }
                break;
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
            _attackData = _draft.FindProperty(_attacks[_selectedIndex].DataPath);
        }

        Repaint();
        SceneView.RepaintAll();
    }

    // 한 번의 저장을 하나의 Undo 단계로 기록.
    private void SaveToSO()
    {
        if (_attackData == null || _draft.targetObject == null || !_draft.hasModifiedProperties) return;

        Undo.IncrementCurrentGroup();
        Undo.SetCurrentGroupName("Save Attack Range");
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

        if (_attacks[_selectedIndex].RangeEditor.DrawSceneHandles(_attackData))
        {
            Repaint();
            sceneView.Repaint();
        }
    }
}
