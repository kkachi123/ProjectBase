namespace ProjectRE
{
    using System.Collections.Generic;

    public interface IAttackLoadoutSource
    {
        /// <summary>장착된 원본 공격 에셋과 표시 이름 조회.</summary>
        IEnumerable<(AgentAttackSO Asset, string Label)> GetEquippedAttacks();
    }

    /// <summary>Combat Editor에서 사각형 타격을 편집할 수 있는 공격.</summary>
    public interface IAttackBoxSource
    {
        /// <summary>사각형 타격의 오프셋 기준.</summary>
        AttackBoxOffsetMode BoxOffsetMode { get; }
    }
}
