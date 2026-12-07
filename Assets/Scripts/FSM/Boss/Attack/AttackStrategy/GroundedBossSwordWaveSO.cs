namespace ProjectRE
{
    using UnityEngine;

    /// <summary>내려찍기 Cue에서 사각형 타격 후 고정 방향으로 검기를 발사한다.</summary>
    [CreateAssetMenu(menuName = "Boss/Grounded/Sword Wave")]
    public sealed class GroundedBossSwordWaveSO : GroundedBossBoxAttackSO
    {
        [SerializeField, Tooltip("내려찍기와 검기 발사를 실행하는 Animation Event의 정수 인자입니다.")]
        private int _hitCue = 5;
        [SerializeField, Tooltip("회복으로 넘어가는 Animation Event의 정수 인자입니다.")]
        private int _completeCue = 6;
        [SerializeField] private ProjectileDataSO _projectile;
        [SerializeField, Min(0f)] private float _projectileDamage = 2f;
        [SerializeField, Tooltip("보스 원점에서 바라보는 쪽과 위쪽을 기준으로 한 발사 위치입니다.")]
        private Vector2 _spawnOffset = new(1.2f, 1.2f);
        [SerializeField] private LayerMask _projectileTargets;

        private Vector2 _direction;
        private bool _hasStruck;
        private AttackRangeIndicator2D _pathIndicator;
        private BoxCollider2D _projectileBox;
        private Vector2 _warningOrigin;

        private protected override void InitializeGrounded(GroundedBossAttackContext context)
        {
            _pathIndicator = context.ProjectilePathIndicator;
            _projectileBox = _projectile.Prefab.GetComponent<BoxCollider2D>();
        }

        protected override void OnPrepare()
        {
            _direction = Motor.transform.localScale.x < 0f ? Vector2.left : Vector2.right;
            _hasStruck = false;
            RefreshWarnings();
        }

        public override void FixedExecute(float deltaTime)
        {
            if (!_hasStruck && !IsComplete && (Vector2)Motor.transform.position != _warningOrigin)
                RefreshWarnings();
        }

        private void RefreshWarnings()
        {
            _warningOrigin = Motor.transform.position;
            ShowHitWarning();
            if (_pathIndicator == null || _projectileBox == null)
                return;

            var (position, rotation) = GetLaunchPose();
            var toWorld = Matrix4x4.TRS(position, rotation, _projectile.Prefab.transform.localScale);
            var (center, size, angle) = AgentProjectile2D.GetBoxCastPose(_projectileBox, toWorld);
            float distance = _projectile.Speed * _projectile.Lifetime;
            RaycastHit2D obstacle = Physics2D.BoxCast(center, size, angle, _direction, distance, _projectile.ObstacleMask);
            if (obstacle.collider != null)
                distance = obstacle.distance;

            if (distance <= 0f)
            {
                _pathIndicator.Hide();
                return;
            }

            center += _direction * (distance * 0.5f);
            size.x += distance;
            _pathIndicator.ShowFilledBox(center, size);
        }

        public override void OnFrame(int cue)
        {
            if (IsComplete)
                return;

            if (cue == _completeCue)
            {
                TryComplete();
                return;
            }

            if (cue != _hitCue || _hasStruck)
                return;

            _hasStruck = true;
            HideHitWarning();
            HidePathWarning();
            ApplyHit();

            Vector2 origin = Motor.transform.position;
            var (start, rotation) = GetLaunchPose();
            var wave = Instantiate(_projectile.Prefab, start, rotation);
            wave.Initialize(_projectile, _direction, _projectileDamage, _projectileTargets, origin);
        }

        private (Vector2 Position, Quaternion Rotation) GetLaunchPose()
        {
            Vector2 origin = Motor.transform.position;
            Vector2 position = origin + new Vector2(_spawnOffset.x * _direction.x, _spawnOffset.y);
            Quaternion rotation = Quaternion.Euler(0f, _direction.x < 0f ? 180f : 0f, 0f);
            return (position, rotation);
        }

        private void HidePathWarning()
        {
            if (_pathIndicator != null)
                _pathIndicator.Hide();
        }

        public override void End()
        {
            HidePathWarning();
            base.End();
        }
    }
}
