namespace ProjectRE
{
    using UnityEngine;

    /// <summary>타격 Cue에서 사각형 피해를 적용하고 모션 끝 Cue에서 공격을 완료한다.</summary>
    [CreateAssetMenu(menuName = "Boss/Grounded/Cleave")]
    public sealed class GroundedBossCleaveSO : GroundedBossBoxAttackSO
    {
        [SerializeField, Tooltip("사각형 타격을 실행하는 Animation Event의 정수 인자입니다.")]
        private int _hitCue = 1;
        [SerializeField, Tooltip("공격 모션을 완료하는 Animation Event의 정수 인자입니다.")]
        private int _completeCue = 10;
        private bool _hitApplied;

        protected override void OnPrepare() => _hitApplied = false;

        public override void OnFrame(int cue)
        {
            if (cue == _hitCue && !_hitApplied && !IsComplete)
            {
                _hitApplied = true;
                ApplyHit();
            }

            if (cue == _completeCue)
                Finish(false);
        }
    }
}
