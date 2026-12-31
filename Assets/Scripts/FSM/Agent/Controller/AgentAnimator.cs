namespace ProjectRE
{
    using UnityEngine;

    /// <summary>모든 Agent가 함께 쓰는 피격·사망 모션 값을 Animator에 전달한다.</summary>
    public class AgentAnimator : MonoBehaviour, IHitAnimation, IDeathAnimation
    {
        [SerializeField] protected AgentAnimationDataSO _animationData;
        [SerializeField] protected Animator _anim;

        private int _hit, _death;

        // 데이터의 파라미터 이름을 해시로 바꿔 둔다. 파생 클래스는 자기 파라미터를 더한다.
        public virtual void Initialize()
        {
            _hit = Animator.StringToHash(_animationData.IsHitBool);
            _death = Animator.StringToHash(_animationData.IsDeathBool);
        }

        public void SetHit(bool value) => _anim.SetBool(_hit, value);
        public void SetDeath(bool value) => _anim.SetBool(_death, value);
    }
}
