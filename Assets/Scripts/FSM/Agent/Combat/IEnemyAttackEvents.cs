namespace ProjectRE
{
    using System;

    /// <summary>적 공격 Handler가 Attack State 진입마다 시작한 공격을 알리는 계약.</summary>
    public interface IEnemyAttackEvents
    {
        event Action<EnemyAttackSO> AttackBegan;
    }
}
