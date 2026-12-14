namespace ProjectRE
{
    using System;
    using System.Collections.Generic;
    using UnityEditor;
    using UnityEngine;

    /// <summary>Cue별 재생 시점 설명·후보 클립·확인 여부·메모를 보관하는 Editor 전용 점검 기록.</summary>
    public class SoundCueReview : ScriptableObject
    {
        public const string AssetPath = "Assets/Editor/Sound/SoundCueReview.asset";

        [Serializable]
        public class Entry
        {
            public SoundCue Cue;
            [Tooltip("재생 시점과 연결 위치입니다.")]
            [TextArea] public string Description;
            public List<AudioClip> Candidates = new();
            public bool Reviewed;
            [TextArea] public string Memo;
        }

        [SerializeField] private List<Entry> _entries = new();

        public IReadOnlyList<Entry> Entries => _entries;

        /// <summary>Cue의 기록을 찾고, 없으면 만든다. 호출하는 쪽이 Undo를 기록한다.</summary>
        public Entry GetOrAdd(SoundCue cue)
        {
            foreach (Entry entry in _entries)
                if (entry.Cue == cue) return entry;

            var added = new Entry { Cue = cue };
            _entries.Add(added);
            return added;
        }

        public static SoundCueReview LoadOrCreate()
        {
            var review = AssetDatabase.LoadAssetAtPath<SoundCueReview>(AssetPath);
            if (review != null) return review;

            review = CreateInstance<SoundCueReview>();
            AssetDatabase.CreateAsset(review, AssetPath);
            return review;
        }
    }
}
