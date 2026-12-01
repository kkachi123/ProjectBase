namespace ProjectRE
{
    using System.Collections.Generic;
    using UnityEngine;

    public interface IAttackLoadoutSource
    {
        /// <summary>장착된 원본 공격 에셋과 표시 이름 조회.</summary>
        IEnumerable<(ScriptableObject Asset, string Label)> GetEquippedAttacks();
    }

    public interface IAttackDataSource
    {
        /// <summary>AttackData 단일 값 또는 배열의 직렬화 필드 이름.</summary>
        string AttackDataFieldName { get; }

        /// <summary>사각형 타격의 오프셋 기준.</summary>
        AttackBoxOffsetMode BoxOffsetMode { get; }
    }
}
