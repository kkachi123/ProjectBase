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
        /// <summary>거리·시야 검사에서 감지한 대상. 지상 추적의 높이 조건은 HasValidTarget에 반영한다.</summary>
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
                && PlayerCollider.gameObject.activeInHierarchy && !Managers.Instance.AdventureRun.IsArrivalGraceActive
                && _detector.CanDetect(PlayerCollider);
            Root = detected ? _health.transform : null;
            _meetsTrackingConditions = detected && CanTrackDetectedTarget();
        }

        /// <summary>공통 감지를 통과한 대상에 적용하는 몬스터별 추가 추적 조건.</summary>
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
