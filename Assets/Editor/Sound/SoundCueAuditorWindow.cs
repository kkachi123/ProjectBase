namespace ProjectRE
{
    using System.Collections.Generic;
    using System.Linq;
    using UnityEditor;
    using UnityEngine;

    /// <summary>모든 Cue의 현재 클립과 후보를 듣고, 후보를 Cue에 넣고, 확인 여부를 기록하는 점검 창.</summary>
    public class SoundCueAuditorWindow : EditorWindow
    {
        private const float ListWidth = 240f;
        private const float PlayButtonWidth = 28f;

        private readonly EditorSoundPreview _preview = new();
        private SoundCueReview _review;
        private List<SoundCue> _cues = new();
        private SoundCue _selected;
        private bool _unreviewedOnly;
        private string _search = string.Empty;
        private bool _volumeChanged;
        private Vector2 _listScroll;
        private Vector2 _detailScroll;
        private AudioClip _lastPlaying;

        [MenuItem("Window/Custom/Sound Cue Auditor")]
        public static void ShowWindow() => GetWindow<SoundCueAuditorWindow>("Sound Cue Auditor");

        private void OnEnable()
        {
            _review = SoundCueReview.LoadOrCreate();
            RefreshCues();
            Undo.undoRedoPerformed += Repaint;
        }

        private void OnDisable()
        {
            Undo.undoRedoPerformed -= Repaint;
            _preview.Dispose();
            SaveSelected();
        }

        private void OnFocus() => RefreshCues();

        // 재생이 끝나면 ■ 버튼을 ▶로 되돌린다.
        private void Update()
        {
            AudioClip playing = _preview.PlayingClip;
            if (playing == _lastPlaying) return;

            _lastPlaying = playing;
            Repaint();
        }

        private void RefreshCues()
        {
            _cues = AssetDatabase.FindAssets("t:SoundCue")
                .Select(guid => AssetDatabase.LoadAssetAtPath<SoundCue>(AssetDatabase.GUIDToAssetPath(guid)))
                .OrderBy(cue => cue.name)
                .ToList();
        }

        private void OnGUI()
        {
            DrawToolbar();
            EditorGUILayout.BeginHorizontal();
            DrawCueList();
            DrawDetail();
            EditorGUILayout.EndHorizontal();

            // 슬라이더를 놓은 뒤에 한 번 저장한다.
            if (_volumeChanged && GUIUtility.hotControl == 0)
            {
                SoundCueClipApplier.Save(_selected);
                _volumeChanged = false;
            }
        }

        private void DrawToolbar()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            _unreviewedOnly = GUILayout.Toggle(_unreviewedOnly, "미확인만", EditorStyles.toolbarButton, GUILayout.Width(70f));
            _search = EditorGUILayout.TextField(_search, EditorStyles.toolbarSearchField);
            int reviewed = _cues.Count(cue => _review.Entries.Any(entry => entry.Cue == cue && entry.Reviewed));
            GUILayout.Label($"확인 {reviewed}/{_cues.Count}", EditorStyles.miniLabel, GUILayout.Width(80f));
            if (GUILayout.Button("■ 정지", EditorStyles.toolbarButton, GUILayout.Width(50f))) _preview.Stop();
            EditorGUILayout.EndHorizontal();
        }

        private void DrawCueList()
        {
            _listScroll = EditorGUILayout.BeginScrollView(_listScroll, GUILayout.Width(ListWidth));
            string group = null;
            foreach (SoundCue cue in _cues)
            {
                bool isReviewed = IsReviewed(cue);
                if (_unreviewedOnly && isReviewed) continue;
                if (_search.Length > 0 && cue.name.IndexOf(_search, System.StringComparison.OrdinalIgnoreCase) < 0) continue;

                string cueGroup = GroupOf(cue);
                if (cueGroup != group)
                {
                    group = cueGroup;
                    EditorGUILayout.LabelField(group, EditorStyles.boldLabel);
                }

                string label = (isReviewed ? "✓ " : "   ") + cue.name;
                GUIStyle style = cue == _selected ? EditorStyles.selectionRect : EditorStyles.label;
                if (GUILayout.Button(label, style)) Select(cue);
            }
            EditorGUILayout.EndScrollView();
        }

        private void DrawDetail()
        {
            _detailScroll = EditorGUILayout.BeginScrollView(_detailScroll);
            if (_selected == null)
            {
                EditorGUILayout.HelpBox("왼쪽에서 Cue를 고르세요.", MessageType.Info);
                EditorGUILayout.EndScrollView();
                return;
            }

            SoundCueReview.Entry entry = _review.GetOrAdd(_selected);

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(_selected.name, EditorStyles.largeLabel);
            if (GUILayout.Button("Cue 선택", GUILayout.Width(70f))) EditorGUIUtility.PingObject(_selected);
            EditorGUILayout.EndHorizontal();

            DrawReviewFields(entry);
            EditorGUILayout.Space();
            DrawCurrentClips();
            EditorGUILayout.Space();
            DrawCandidates(entry);
            EditorGUILayout.EndScrollView();
        }

        private void DrawReviewFields(SoundCueReview.Entry entry)
        {
            EditorGUI.BeginChangeCheck();
            string description = EditorGUILayout.TextField("재생 시점", entry.Description);
            bool reviewed = EditorGUILayout.Toggle("확인", entry.Reviewed);
            EditorGUILayout.LabelField("메모");
            string memo = EditorGUILayout.TextArea(entry.Memo, GUILayout.MinHeight(36f));
            if (!EditorGUI.EndChangeCheck()) return;

            Undo.RecordObject(_review, "Edit Sound Review");
            entry.Description = description;
            entry.Reviewed = reviewed;
            entry.Memo = memo;
            EditorUtility.SetDirty(_review);
        }

        private void DrawCurrentClips()
        {
            EditorGUILayout.LabelField("현재 클립", EditorStyles.boldLabel);

            EditorGUI.BeginChangeCheck();
            float volume = EditorGUILayout.Slider("음량", _selected.Volume, 0f, 1f);
            if (EditorGUI.EndChangeCheck())
            {
                SoundCueClipApplier.SetVolume(_selected, volume);
                _volumeChanged = true;
            }

            if (_selected.Clips.Length > 0 && GUILayout.Button("게임처럼 재생 (무작위 클립)"))
                _preview.Play(_selected.Clips[Random.Range(0, _selected.Clips.Length)], _selected.Volume);

            AudioClip[] clips = _selected.Clips;
            for (int i = 0; i < clips.Length; i++)
            {
                EditorGUILayout.BeginHorizontal();
                DrawPlayButton(clips[i]);
                DrawClipLabel(clips[i]);
                if (GUILayout.Button("빼기", GUILayout.Width(44f)))
                {
                    SoundCueClipApplier.RemoveClip(_selected, i);
                    GUIUtility.ExitGUI();
                }
                EditorGUILayout.EndHorizontal();
            }
        }

        private void DrawCandidates(SoundCueReview.Entry entry)
        {
            EditorGUILayout.LabelField("후보", EditorStyles.boldLabel);
            for (int i = 0; i < entry.Candidates.Count; i++)
            {
                AudioClip clip = entry.Candidates[i];
                EditorGUILayout.BeginHorizontal();
                DrawPlayButton(clip);
                DrawClipLabel(clip);
                if (GUILayout.Button("추가", GUILayout.Width(44f))) SoundCueClipApplier.AddClip(_selected, clip);
                if (GUILayout.Button("교체", GUILayout.Width(44f))) SoundCueClipApplier.ReplaceClips(_selected, clip);
                if (GUILayout.Button("✕", GUILayout.Width(24f)))
                {
                    Undo.RecordObject(_review, "Remove Sound Candidate");
                    entry.Candidates.RemoveAt(i);
                    EditorUtility.SetDirty(_review);
                    GUIUtility.ExitGUI();
                }
                EditorGUILayout.EndHorizontal();
            }

            DrawCandidateDropArea(entry);
        }

        // Project 창에서 클립을 끌어 놓으면 후보에 더한다.
        private void DrawCandidateDropArea(SoundCueReview.Entry entry)
        {
            Rect area = GUILayoutUtility.GetRect(0f, 36f, GUILayout.ExpandWidth(true));
            GUI.Box(area, "여기에 클립을 끌어 놓아 후보 추가", EditorStyles.helpBox);

            Event current = Event.current;
            if (!area.Contains(current.mousePosition)) return;
            if (current.type != EventType.DragUpdated && current.type != EventType.DragPerform) return;

            AudioClip[] dropped = DragAndDrop.objectReferences.OfType<AudioClip>().ToArray();
            if (dropped.Length == 0) return;

            DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
            if (current.type != EventType.DragPerform) return;

            DragAndDrop.AcceptDrag();
            Undo.RecordObject(_review, "Add Sound Candidates");
            foreach (AudioClip clip in dropped)
                if (!entry.Candidates.Contains(clip)) entry.Candidates.Add(clip);
            EditorUtility.SetDirty(_review);
            current.Use();
        }

        private void DrawPlayButton(AudioClip clip)
        {
            bool isPlaying = _preview.PlayingClip == clip;
            if (!GUILayout.Button(isPlaying ? "■" : "▶", GUILayout.Width(PlayButtonWidth))) return;

            if (isPlaying) _preview.Stop();
            else _preview.Play(clip, _selected.Volume);
        }

        private static void DrawClipLabel(AudioClip clip)
        {
            using (new EditorGUI.DisabledScope(true))
                EditorGUILayout.ObjectField(clip, typeof(AudioClip), false);
            GUILayout.Label($"{clip.length:0.00}s", GUILayout.Width(48f));
        }

        private void Select(SoundCue cue)
        {
            SaveSelected();
            _preview.Stop();
            _selected = cue;
            // 처음 고른 Cue는 빈 기록을 만들어 둔다.
            _review.GetOrAdd(cue);
            EditorUtility.SetDirty(_review);
            GUI.FocusControl(null);
        }

        private void SaveSelected()
        {
            AssetDatabase.SaveAssetIfDirty(_review);
            if (_selected != null) SoundCueClipApplier.Save(_selected);
        }

        private bool IsReviewed(SoundCue cue) => _review.Entries.Any(entry => entry.Cue == cue && entry.Reviewed);

        // 이름의 첫 '_' 앞부분(BGM, SFX, UI, Goblin 등)으로 묶는다.
        private static string GroupOf(SoundCue cue)
        {
            int split = cue.name.IndexOf('_');
            return split > 0 ? cue.name.Substring(0, split) : cue.name;
        }
    }
}
