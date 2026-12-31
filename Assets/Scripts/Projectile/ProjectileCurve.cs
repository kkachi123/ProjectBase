namespace ProjectRE
{
    using UnityEngine;

    /// <summary>옆으로 벌어졌다가 정한 시간에 목표를 지나는 탄환의 길. 목표를 지난 뒤에는 곧게 나아간다.</summary>
    internal readonly struct ProjectileCurve
    {
        // 앞쪽에서 먼저 벌어지도록 시작점에 가까운 곳에서 당긴다.
        private const float BendPosition = 0.35f;

        private readonly Vector2 _start;
        private readonly Vector2 _bend;
        private readonly Vector2 _target;
        private readonly float _travelTime;

        /// <param name="side">진행 방향의 왼쪽으로 당기는 거리. 음수면 오른쪽으로 당긴다.</param>
        /// <param name="travelTime">목표에 닿을 때까지의 시간(초).</param>
        public ProjectileCurve(Vector2 start, Vector2 target, float side, float travelTime)
        {
            _start = start;
            _target = target;
            _travelTime = travelTime;
            _bend = Vector2.Lerp(start, target, BendPosition) + Vector2.Perpendicular(target - start).normalized * side;
        }

        /// <summary>쏜 뒤 지난 시간의 위치.</summary>
        public Vector2 GetPosition(float elapsed)
        {
            float progress = elapsed / _travelTime;
            if (progress > 1f)
                return _target + 2f * (progress - 1f) * (_target - _bend);

            return Vector2.Lerp(Vector2.Lerp(_start, _bend, progress), Vector2.Lerp(_bend, _target, progress), progress);
        }

        /// <summary>쏜 뒤 지난 시간에 나아가는 방향의 각도. 오른쪽이 0도다.</summary>
        public float GetAngle(float elapsed)
        {
            Vector2 direction = Vector2.Lerp(_bend - _start, _target - _bend, elapsed / _travelTime);
            return Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        }
    }
}
