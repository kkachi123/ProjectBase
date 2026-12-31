namespace ProjectRE
{
    using System;
    using UnityEngine;

    /// <summary>발사 프레임부터 정한 횟수와 간격으로 부채꼴 발사를 되풀이한다.</summary>
    [CreateAssetMenu(menuName = "Boss/Radial Volley")]
    public sealed class BossRadialVolleySO : BossAttackSO
    {
        [SerializeField, Tooltip("보스 원점에서 쏘는 자리까지의 거리입니다. 돌아서는 보스는 X가 몸과 함께 뒤집힙니다.")]
        private Vector2 _muzzleOffset;
        [SerializeField] private RadialShotPattern _pattern = new(90f, 15f, 3);
        [SerializeField, Min(1)] private int _repetitions = 1;
        [SerializeField, Min(0f)] private float _interval;

        [Header("탄환")]
        [SerializeField] private ProjectileDataSO _projectile;
        [SerializeField, Min(0f)] private float _damage = 2f;
        [SerializeField] private LayerMask _targetMask;

        private Transform _owner;
        private Action<float> _face;
        private BossAnimator _animator;
        private RadialProjectileLauncher2D _launcher;
        private int _firedCount;
        private float _nextShotAt;

        private protected override void OnInitialize(BossAttackContext context)
        {
            _owner = context.Owner;
            _face = context.Face;
            _animator = _owner.GetComponent<BossAnimator>();
            _launcher = new RadialProjectileLauncher2D(_owner.gameObject.scene, _projectile, _damage, _targetMask,
                context.Health);
        }

        protected override void OnBegin(float direction)
        {
            _firedCount = 0;
            _animator.SetAttackStep(0);
            _face?.Invoke(direction);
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

        private void Fire()
        {
            Vector2 origin = _owner.TransformPoint(_muzzleOffset);
            _launcher.Launch(origin, _pattern, _firedCount, AttackDirection);
            _firedCount++;
            _nextShotAt += _interval;

            // 반복하던 시전 동작을 마무리 동작으로 넘긴다.
            if (_firedCount == _repetitions)
                _animator.SetAttackStep(1);
        }
    }
}
