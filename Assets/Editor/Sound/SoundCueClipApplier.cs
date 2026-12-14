namespace ProjectRE
{
    using UnityEditor;
    using UnityEngine;

    /// <summary>Cue의 클립 목록·음량을 Undo와 함께 바꾸고, 새로 넣는 클립에 사운드 Import 규칙을 적용한다.</summary>
    public static class SoundCueClipApplier
    {
        private const string ClipsField = "_clips";
        private const string VolumeField = "_volume";
        private const string BgmPrefix = "BGM_";
        private const float VorbisQuality = 0.7f;
        private const uint MaxSampleRate = 44100;

        /// <summary>클립을 목록 끝에 더한다. 이미 있으면 그대로 둔다.</summary>
        public static void AddClip(SoundCue cue, AudioClip clip)
        {
            var so = new SerializedObject(cue);
            SerializedProperty clips = so.FindProperty(ClipsField);
            for (int i = 0; i < clips.arraySize; i++)
                if (clips.GetArrayElementAtIndex(i).objectReferenceValue == clip) return;

            clips.InsertArrayElementAtIndex(clips.arraySize);
            clips.GetArrayElementAtIndex(clips.arraySize - 1).objectReferenceValue = clip;
            Apply(so, cue, "Add Sound Clip");
            ApplyImportRules(cue, clip);
        }

        /// <summary>클립 목록을 이 클립 하나로 바꾼다.</summary>
        public static void ReplaceClips(SoundCue cue, AudioClip clip)
        {
            var so = new SerializedObject(cue);
            SerializedProperty clips = so.FindProperty(ClipsField);
            clips.arraySize = 1;
            clips.GetArrayElementAtIndex(0).objectReferenceValue = clip;
            Apply(so, cue, "Replace Sound Clips");
            ApplyImportRules(cue, clip);
        }

        public static void RemoveClip(SoundCue cue, int index)
        {
            var so = new SerializedObject(cue);
            so.FindProperty(ClipsField).DeleteArrayElementAtIndex(index);
            Apply(so, cue, "Remove Sound Clip");
        }

        /// <summary>음량을 바꾼다. 슬라이더를 끄는 동안 반복 호출되므로 저장은 <see cref="Save"/>에서 한다.</summary>
        public static void SetVolume(SoundCue cue, float volume)
        {
            var so = new SerializedObject(cue);
            so.FindProperty(VolumeField).floatValue = Mathf.Clamp01(volume);
            so.ApplyModifiedProperties();
        }

        public static void Save(SoundCue cue) => AssetDatabase.SaveAssetIfDirty(cue);

        private static void Apply(SerializedObject so, SoundCue cue, string undoName)
        {
            // ApplyModifiedProperties가 Undo를 기록한다.
            so.ApplyModifiedProperties();
            Undo.SetCurrentGroupName(undoName);
            Save(cue);
        }

        // 배경음은 Streaming, 효과음은 Decompress On Load·Mono. 44.1kHz보다 높으면 낮춘다.
        private static void ApplyImportRules(SoundCue cue, AudioClip clip)
        {
            var importer = (AudioImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(clip));
            bool isBgm = cue.name.StartsWith(BgmPrefix);

            AudioImporterSampleSettings settings = importer.defaultSampleSettings;
            AudioImporterSampleSettings wanted = settings;
            wanted.compressionFormat = AudioCompressionFormat.Vorbis;
            wanted.quality = VorbisQuality;
            wanted.loadType = isBgm ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad;
            if (settings.sampleRateSetting == AudioSampleRateSetting.PreserveSampleRate && clip.frequency > MaxSampleRate)
            {
                wanted.sampleRateSetting = AudioSampleRateSetting.OverrideSampleRate;
                wanted.sampleRateOverride = MaxSampleRate;
            }

            bool settingsMatch = wanted.compressionFormat == settings.compressionFormat
                && Mathf.Approximately(wanted.quality, settings.quality)
                && wanted.loadType == settings.loadType
                && wanted.sampleRateSetting == settings.sampleRateSetting
                && wanted.sampleRateOverride == settings.sampleRateOverride;
            if (settingsMatch && importer.forceToMono == !isBgm) return;

            importer.defaultSampleSettings = wanted;
            importer.forceToMono = !isBgm;
            importer.SaveAndReimport();
        }
    }
}
