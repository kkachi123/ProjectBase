namespace ProjectRE
{
    using UnityEngine;

    /// <summary>일반 몬스터가 바인딩한 Player의 공통 감지 판정.</summary>
    public abstract class MonsterTargetHandler : IMonsterTarget
    {
        private readonly PlayerDetector _detector;
        private Health _health;
        private bool _meetsTrackingConditions;

        protected Collider2D PlayerCollider { get; private set; }
        public Transform Root { get; private set; }
        public bool HasValidTarget => Root != null && _meetsTrackingConditions;

        protected MonsterTargetHandler(PlayerDetector detector) => _detector = detector;

        public void BindPlayer(Health health, Collider2D bodyCollider)
        {
            _health = health;
            PlayerCollider = bodyCollider;
            Refresh();
        }

        public void Refresh()
        {
            bool detected = PlayerCollider != null && !_health.IsDead.Value && PlayerCollider.enabled
                && PlayerCollider.gameObject.activeInHierarchy && _detector.CanDetect(PlayerCollider);
            Root = detected ? _health.transform : null;
            _meetsTrackingConditions = detected && CanTrackDetectedTarget();
        }

        protected virtual bool CanTrackDetectedTarget() => true;

        public void Clear()
        {
            Root = null;
            _meetsTrackingConditions = false;
            PlayerCollider = null;
            _health = null;
        }
    }
}
