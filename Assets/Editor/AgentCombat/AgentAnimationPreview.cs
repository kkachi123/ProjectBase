namespace ProjectRE.EditorTools
{
    using System;
    using UnityEditor;
    using UnityEngine;

    /// <summary>캐릭터의 클립을 골라 원하는 시점의 자세를 화면에 미리 보여 준다.</summary>
    [Serializable]
    internal sealed class AgentAnimationPreview
    {
        // 스크립트를 다시 컴파일해도 고른 클립과 시점을 유지한다.
        [SerializeField] private AnimationClip _clip;
        [SerializeField] private float _time;

        private Animator _animator;
        private bool _isPreviewing;

        /// <summary>이전 캐릭터의 자세를 되돌리고 새 캐릭터를 대상으로 삼는다. 고른 클립은 유지한다.</summary>
        public void SetAnimator(Animator animator)
        {
            Stop();
            _animator = animator;
        }

        public void ClearClip()
        {
            _clip = null;
            _time = 0f;
        }

        public void Draw()
        {
            DrawClipPopup();
            _clip = (AnimationClip)EditorGUILayout.ObjectField("Clip Asset", _clip, typeof(AnimationClip), false);

            EditorGUI.BeginChangeCheck();
            _time = EditorGUILayout.Slider("Timeline", _time, 0f, 1f);
            if (EditorGUI.EndChangeCheck()) Sample();
            if (GUILayout.Button("Reset Pose / Stop Mode")) Stop();
        }

        // 캐릭터의 Animator Controller가 쓰는 클립 목록.
        private void DrawClipPopup()
        {
            if (_animator == null || _animator.runtimeAnimatorController == null) return;

            AnimationClip[] clips = _animator.runtimeAnimatorController.animationClips;
            if (clips.Length == 0) return;

            string[] clipNames = Array.ConvertAll(clips, clip => clip.name);
            EditorGUI.BeginChangeCheck();
            int index = EditorGUILayout.Popup("Select Clip", Array.IndexOf(clips, _clip), clipNames);
            if (EditorGUI.EndChangeCheck() && index >= 0)
            {
                _clip = clips[index];
                _time = 0f;
            }
        }

        private void Sample()
        {
            if (_animator == null || _clip == null) return;

            if (!_isPreviewing)
            {
                // Animation 창처럼 다른 도구가 쓰는 중이면 끼어들지 않는다.
                if (AnimationMode.InAnimationMode()) return;

                AnimationMode.StartAnimationMode();
                _isPreviewing = true;
            }

            AnimationMode.BeginSampling();
            AnimationMode.SampleAnimationClip(_animator.gameObject, _clip, _time * _clip.length);
            AnimationMode.EndSampling();

            EditorApplication.QueuePlayerLoopUpdate();
            SceneView.RepaintAll();
        }

        /// <summary>미리보기를 끝내고 원래 자세로 되돌린다.</summary>
        public void Stop()
        {
            if (!_isPreviewing) return;

            if (AnimationMode.InAnimationMode())
                AnimationMode.StopAnimationMode();

            _isPreviewing = false;
            SceneView.RepaintAll();
        }
    }
}
