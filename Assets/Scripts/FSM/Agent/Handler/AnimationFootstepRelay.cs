namespace ProjectRE
{
    using System;
    using UnityEngine;

    /// <summary>이동 클립의 발 닿는 프레임 Animation Event를 C# 이벤트로 전달한다. Animator가 있는 오브젝트에 붙인다.</summary>
    public class AnimationFootstepRelay : MonoBehaviour
    {
        /// <summary>발이 땅에 닿는 프레임마다 발 번호(클립 Event의 정수 인자)와 함께 발생한다.</summary>
        public event Action<int> Stepped;

        /// <summary>클립 Animation Event가 호출한다.</summary>
        public void OnFootstep(int foot) => Stepped?.Invoke(foot);
    }
}
