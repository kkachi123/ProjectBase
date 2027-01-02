namespace ProjectRE
{
    using UnityEngine;

    /// <summary>한 자리에서 시작해 전투 구역 양 끝까지 차례로 불을 놓는다.</summary>
    internal sealed class FirePillarSpread
    {
        private readonly FirePillarPool _pillars;
        private readonly BossEncounter _encounter;
        private readonly float _spacing;
        private readonly float _interval;
        private Vector2 _origin;
        private bool _isSpreading;
        private int _step;
        private float _nextAt;

        public bool IsActive => _isSpreading || _pillars.HasBurning;

        public FirePillarSpread(FirePillarPool pillars, BossEncounter encounter, float spacing, float interval)
        {
            _pillars = pillars;
            _encounter = encounter;
            _spacing = spacing;
            _interval = interval;
        }

        public void Begin(Vector2 origin)
        {
            _origin = origin;
            _isSpreading = true;
            _step = 0;
            _nextAt = Time.time;
        }

        /// <summary>불이 번지는 동안 계속 호출한다.</summary>
        public void Tick()
        {
            if (!_isSpreading || Time.time < _nextAt)
                return;

            bool hasLeft = TryIgnite(-1f, _origin.x - _encounter.MinX);
            bool hasRight = TryIgnite(1f, _encounter.MaxX - _origin.x);
            _isSpreading = hasLeft || hasRight;
            _step++;
            _nextAt += _interval;
        }

        public void Stop()
        {
            _isSpreading = false;
            _pillars.ExtinguishAll();
        }

        // 마지막 불은 구역 끝에 맞춰 놓아 구석이 비지 않게 한다.
        private bool TryIgnite(float direction, float edgeDistance)
        {
            if (_step * _spacing >= edgeDistance)
                return false;

            float distance = Mathf.Min((_step + 0.5f) * _spacing, edgeDistance);
            _pillars.Ignite(new Vector2(_origin.x + direction * distance, _origin.y));
            return true;
        }
    }
}
