namespace ProjectRE
{
    /// <summary>일반 몬스터와 보스의 공격 갱신·이벤트·종료 계약.</summary>
    public abstract class EnemyAttackSO : AgentAttackSO
    {
        public abstract float MaxAttackDistance { get; }

        public virtual void Execute(float deltaTime) { }
        public virtual void FixedExecute(float deltaTime) { }
        public abstract void OnFrame(int parameter);
        public virtual void OnAnimationEnd() { }
        public abstract void End();
    }
}
