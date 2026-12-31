namespace ProjectRE
{
    using UnityEngine;

    /// <summary>data에 정의된 범위로 2D 근접 공격 처리.+ 범위 표시(Gizmos).</summary>
    public class AgentMeleeHitHandler2D : MonoBehaviour
    {
        [Tooltip("타격 사각형 안에서 피해·넉백 대상으로 조회할 Collider2D 레이어입니다.")]
        [SerializeField] private LayerMask _targetLayer;
        private AttackHitData? _previewData;

        /// <summary>피해·넉백 대상 레이어. 투사체처럼 판정을 따로 하는 공격이 같은 대상을 쓰게 한다.</summary>
        public LayerMask TargetLayer => _targetLayer;

        /// <summary>공격 데이터의 피해에 더하는 값. Player 장비가 설정하며 기본은 0이다.</summary>
        public float DamageBonus { get; set; }

        /// <summary>타격 판정을 실행할 때마다 알린다.</summary>
        public event System.Action Performed;
        /// <summary>타격 판정에서 피해를 준 대상이 있으면 알린다.</summary>
        public event System.Action HitLanded;
        /// <summary>피해를 준 대상마다 맞은 위치를 알린다.</summary>
        public event System.Action<Vector2> TargetHit;

        /// <summary>시선 방향을 반영한 실제 타격·Editor 공용 범위 계산.</summary>
        public void GetHitBox(AttackHitData data, out Vector2 center, out Vector2 size)
        {
            Vector2 facing = new Vector2(transform.localScale.x, 0f);
            center = AttackBoxGeometry2D.GetPose(transform.position, data.offset, facing,
                AttackBoxOffsetMode.MirrorHorizontal).Center;
            size = data.size;
        }

        /// <summary>호출 시 전달된 데이터로 피해·넉백 적용. 피해가 들어간 대상이 있으면 true.</summary>
        /// <param name="pushDirection">지정하면 대상이 선 자리와 관계없이 이 방향으로 밀어낸다.</param>
        public bool PerformAttack(AttackHitData? hit, float knockbackMultiplier = 1f, bool pushHorizontally = false,
            Vector2? pushDirection = null)
        {
            if (hit is not AttackHitData data) return false;

            float damage = data.damage + DamageBonus;
            GetHitBox(data, out Vector2 center, out Vector2 size);
            Collider2D[] hitTargets = Physics2D.OverlapBoxAll(center, size, 0f, _targetLayer);
            Performed?.Invoke();
            bool landed = false;
            foreach (Collider2D target in hitTargets)
            {
                // 이 타격에 쓰러지면 Collider가 꺼질 수 있어 피해를 주기 전에 구한다.
                Vector2 hitPoint = GetOverlapCenter(center, size, target.bounds);
                bool damaged;
                if (pushDirection is Vector2 push)
                    damaged = AgentAttackHitUtility2D.ApplyWithKnockback(target, damage, push, knockbackMultiplier);
                else if (pushHorizontally)
                {
                    float offsetX = target.bounds.center.x - transform.position.x;
                    float side = Mathf.Sign(offsetX == 0f ? transform.localScale.x : offsetX);
                    damaged = AgentAttackHitUtility2D.ApplyWithKnockback(target, damage, Vector2.right * side, knockbackMultiplier);
                }
                else
                    damaged = AgentAttackHitUtility2D.Apply(target, damage, transform.position, knockbackMultiplier);

                if (!damaged) continue;
                landed = true;
                TargetHit?.Invoke(hitPoint);
            }

            if (landed) HitLanded?.Invoke();
            return landed;
        }

        /// <summary>타격 사각형과 대상 몸통이 겹친 부분의 가운데.</summary>
        private static Vector2 GetOverlapCenter(Vector2 center, Vector2 size, Bounds target)
        {
            Vector2 min = Vector2.Max(center - size * 0.5f, target.min);
            Vector2 max = Vector2.Min(center + size * 0.5f, target.max);
            return (min + max) * 0.5f;
        }

        /// <summary>실행 선택과 무관한 Gizmo 표시 데이터 설정.</summary>
        public void SetPreviewData(AttackHitData? data) => _previewData = data;

        /// <summary>공격 종료·중단 시 범위 표시 해제.</summary>
        public void ClearPreview() => _previewData = null;

        private void OnDrawGizmos()
        {
            if (!Application.isPlaying || !_previewData.HasValue) return;
            GetHitBox(_previewData.Value, out Vector2 center, out Vector2 size);
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(center, size);
        }
    }
}
