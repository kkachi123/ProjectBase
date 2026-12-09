namespace ProjectRE
{
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>SO의 Animator 파라미터 이름을 해시로 등록하고 공통 피격·사망 모션 값을 전달한다.</summary>
    public class AgentAnimator : MonoBehaviour, IHitAnimation, IDeathAnimation
    {
        protected enum AgentAnimationBoolType
        {
            Hit,
            Death,
        }

        [SerializeField] protected AgentAnimationDataSO _animationData;
        [SerializeField] protected Animator _anim;
        private readonly Dictionary<AgentAnimationBoolType, int> _boolParameters = new();

        public virtual void Initialize()
        {
            Register(_boolParameters, AgentAnimationBoolType.Hit, _animationData.IsHitBool);
            Register(_boolParameters, AgentAnimationBoolType.Death, _animationData.IsDeathBool);
        }

        public void SetHit(bool value) => SetBool(_boolParameters, AgentAnimationBoolType.Hit, value);
        public void SetDeath(bool value) => SetBool(_boolParameters, AgentAnimationBoolType.Death, value);

        protected void Register<T>(Dictionary<T, int> parameters, T type, string parameterName)
        {
            if (!string.IsNullOrWhiteSpace(parameterName))
                parameters[type] = Animator.StringToHash(parameterName);
        }

        // 등록되지 않은 파라미터는 Data 설정 누락이므로 사전 조회 예외로 드러낸다.
        protected void SetBool<T>(Dictionary<T, int> parameters, T type, bool value) =>
            _anim.SetBool(parameters[type], value);

        protected void SetFloat<T>(Dictionary<T, int> parameters, T type, float value) =>
            _anim.SetFloat(parameters[type], value);

        protected void SetInteger<T>(Dictionary<T, int> parameters, T type, int value) =>
            _anim.SetInteger(parameters[type], value);

        protected void Trigger<T>(Dictionary<T, int> parameters, T type) => _anim.SetTrigger(parameters[type]);

        protected void ResetTrigger<T>(Dictionary<T, int> parameters, T type) => _anim.ResetTrigger(parameters[type]);
    }
}
