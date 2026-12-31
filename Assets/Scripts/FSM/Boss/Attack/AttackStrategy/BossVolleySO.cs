namespace ProjectRE
{
    using System;
    using UnityEngine;

    /// <summary>발사 프레임부터 정한 횟수와 간격으로 여러 발을 한꺼번에 쏘는 공격의 공통 진행.</summary>
    public abstract class BossVolleySO : BossAttackSO
    {
        [SerializeField, Tooltip("보스 원점에서 쏘는 자리까지의 거리입니다. 돌아서는 보스는 X가 몸과 함께 뒤집힙니다.")]
        private Vector2 _muzzleOffset;
        [SerializeField, Min(1)] private int _repetitions = 1;
        [SerializeField, Min(0f)] private float _interval;

        [Header("탄환")]
        [SerializeField] private ProjectileDataSO _projectile;
        [SerializeField, Min(0f)] private float _damage = 2f;
        [SerializeField] private LayerMask _targetMask;

        private Transform _owner;
        private Action<float> _face;
        private BossEncounter _encounter;
        private BossAnimator _animator;
        private int _firedCount;
        private float _nextShotAt;

        private protected RadialProjectileLauncher2D Launcher { get; private set; }
        protected Vector2 Muzzle => _owner.TransformPoint(_muzzleOffset);

        private protected override void OnInitialize(BossAttackContext context)
        {
            _owner = context.Owner;
            _face = context.Face;
            _encounter = context.Encounter;
            _animator = _owner.GetComponent<BossAnimator>();
            Launcher = new RadialProjectileLauncher2D(_owner.gameObject.scene, _projectile, _damage, _targetMask,
                context.Health);
        }

        protected override void OnBegin(float direction)
        {
            _firedCount = 0;
            _animator.SetAttackStep(0);
            Face(direction);
        }

        // 시전 동작을 반복하면 신호가 다시 오므로 첫 신호에서만 발사를 시작한다.
        public override void OnFrame(int parameter)
        {
            if (_firedCount > 0)
                return;

            _nextShotAt = Time.time;
            Fire();
        }

        // 남은 발사를 동작과 상관없이 정한 간격으로 이어 간다.
        public override void FixedExecute(float deltaTime)
        {
            if (_firedCount > 0 && _firedCount < _repetitions && Time.time >= _nextShotAt)
                Fire();
        }

        public override void OnAnimationEnd() => TryComplete();

        public override void End() { }

        /// <summary>한 번에 쏘는 탄을 모두 내보낸다. 순서는 0부터 센다.</summary>
        protected abstract void FireVolley(int volley);

        /// <summary>Player 쪽으로 돌아서고 지금 위치를 돌려준다. 돌아서면 쏘는 자리도 바뀌므로 Muzzle보다 먼저 부른다.</summary>
        protected Vector2 FacePlayer()
        {
            Vector2 player = _encounter.PlayerPosition;
            Face(player.x - _owner.position.x);
            return player;
        }

        // 돌아서지 않는 보스는 방향을 바꾸지 않는다.
        private void Face(float direction) => _face?.Invoke(direction);

        private void Fire()
        {
            FireVolley(_firedCount);
            _firedCount++;
            _nextShotAt += _interval;

            // 반복하던 시전 동작을 마무리 동작으로 넘긴다.
            if (_firedCount == _repetitions)
                _animator.SetAttackStep(1);
        }
    }
}
