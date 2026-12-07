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
        [SerializeField, Min(0f), Tooltip("준비 모션 시작부터 내려찍기 Cue까지의 재생 시간입니다.")]
        private float _warningDuration = 0.91f;
        [SerializeField] private ProjectileDataSO _projectile;
        [SerializeField, Min(0f)] private float _projectileDamage = 2f;
        [SerializeField, Tooltip("보스 원점에서 바라보는 쪽과 위쪽을 기준으로 한 발사 위치입니다.")]
        private Vector2 _spawnOffset = new(1.2f, 1.2f);
        [SerializeField] private LayerMask _projectileTargets;

        private Vector2 _direction;
        private bool _hasStruck;
        private AttackRangeIndicator2D _pathIndicator;
        private BoxCollider2D _projectileBox;

        private protected override void InitializeGrounded(GroundedBossAttackContext context)
        {
            _pathIndicator = context.ProjectilePathIndicator;
            _projectileBox = _projectile.Prefab.GetComponent<BoxCollider2D>();
        }

        protected override void OnPrepare()
        {
            _direction = Motor.transform.localScale.x < 0f ? Vector2.left : Vector2.right;
            _hasStruck = false;
            ShowHitWarning(_warningDuration);
            ShowPathWarning();
        }

        // 검기 발사 전, 출발 위치부터 검기가 지나갈 구간을 띠로 표시한다.
        private void ShowPathWarning()
        {
            if (_pathIndicator == null || _projectileBox == null)
                return;

            if (TryGetSwordWavePath(out Vector2 center, out Vector2 size))
                _pathIndicator.ShowFilledBox(center, size);
            else
                _pathIndicator.Hide();
        }

        // 검기의 출발 상자부터 도달 가능한 끝까지 덮는 사각형을 구한다.
        private bool TryGetSwordWavePath(out Vector2 center, out Vector2 size)
        {
            // 발사 위치·회전·스케일을 적용해 프리팹의 Collider 중심을 월드 좌표로 변환한다.
            var (position, rotation) = GetLaunchPose();
            var toWorld = Matrix4x4.TRS(position, rotation, _projectile.Prefab.transform.localScale);
            center = toWorld.MultiplyPoint3x4(_projectileBox.offset);
            // 가로·세로 축의 길이와 방향으로 월드 공간의 상자 크기와 각도를 구한다.
            Vector2 right = toWorld.MultiplyVector(Vector3.right);
            Vector2 up = toWorld.MultiplyVector(Vector3.up);
            size = Vector2.Scale(_projectileBox.size, new Vector2(right.magnitude, up.magnitude));
            float angle = Vector2.SignedAngle(Vector2.right, right);
            // 속도 × 시간(수명) = 이동 거리공식으로 검기 상자를 밀어 첫 지형 충돌에서 전조를 자른다.
            float distance = _projectile.Speed * _projectile.Lifetime;
            RaycastHit2D obstacle = Physics2D.BoxCast(center, size, angle, _direction, distance, _projectile.ObstacleMask);
            if (obstacle.collider != null)
                distance = obstacle.distance;

            if (distance <= 0f)
                return false;

            // 출발 상자부터 도착 상자까지 덮도록 중심은 절반만큼 옮기고 폭은 이동 거리만큼 늘린다.
            center += _direction * (distance * 0.5f);
            size.x += distance;
            return true;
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
