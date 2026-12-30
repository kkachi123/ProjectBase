namespace ProjectRE
{
    using UnityEngine;

    /// <summary>일반 몬스터와 보스의 공격 갱신·이벤트·종료 계약.</summary>
    public abstract class EnemyAttackSO : AgentAttackSO
    {
        [Tooltip("이 공격의 Attack State에 들어갈 때 재생합니다. 비워 두면 시작음 없이 공격합니다.")]
        [SerializeField] private SoundCue _startSound;

        public SoundCue StartSound => _startSound;

        public virtual void Execute(float deltaTime) { }
        public virtual void FixedExecute(float deltaTime) { }
        public abstract void OnFrame(int parameter);
        public virtual void OnAnimationEnd() { }
        public abstract void End();
    }
}
