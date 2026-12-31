namespace ProjectRE
{
    using System;
    using UnityEngine;

    /// <summary>한 점에서 나눠 쏘는 탄환의 수와 각도로 각 탄의 방향을 계산한다.</summary>
    /// <remarks>0도는 바로 아래, 90도는 보는 쪽의 수평이다.</remarks>
    [Serializable]
    internal struct RadialShotPattern
    {
        [SerializeField, Tooltip("가운데 방향입니다. 0도는 바로 아래, 90도는 보는 쪽의 수평입니다.")]
        private float _centerAngle;
        [SerializeField, Min(0f)] private float _angleStep;
        [SerializeField, Min(1)] private int _count;
        [SerializeField, Tooltip("짝수 번째 발사에서 전체를 트는 각도입니다.")]
        private float _alternateTurn;

        public int Count => _count;

        // 인스펙터에서 새 공격을 만들 때 쓸 처음 값을 정한다.
        public RadialShotPattern(float centerAngle, float angleStep, int count)
        {
            _centerAngle = centerAngle;
            _angleStep = angleStep;
            _count = count;
            _alternateTurn = 0f;
        }

        /// <summary>탄 수와 간격은 그대로 두고 가운데 방향만 바꾼다. 보는 쪽의 뒤도 겨눌 수 있다.</summary>
        public RadialShotPattern AimedAt(Vector2 direction, float facing)
        {
            RadialShotPattern aimed = this;
            aimed._centerAngle = Mathf.Atan2(direction.x * facing, -direction.y) * Mathf.Rad2Deg;
            return aimed;
        }

        /// <summary>몇 번째 발사의 몇 번째 탄인지에 따라 방향을 구한다. 두 순서는 0부터 센다.</summary>
        public Vector2 GetDirection(int shot, int volley, float facing)
        {
            float turn = volley % 2 == 1 ? _alternateTurn : 0f;
            float angle = (_centerAngle + turn + _angleStep * (shot - (_count - 1) * 0.5f)) * Mathf.Deg2Rad;
            return new Vector2(Mathf.Sin(angle) * facing, -Mathf.Cos(angle));
        }
    }
}
