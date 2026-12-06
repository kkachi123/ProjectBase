namespace ProjectRE
{
    using UnityEngine;

    /// <summary>Cleave 타격 Cue에서 사각형 피해를 한 번 적용하고 회복 가능 상태로 전환한다.</summary>
    [CreateAssetMenu(menuName = "Boss/Grounded/Cleave")]
    public sealed class GroundedBossCleaveSO : GroundedBossBoxAttackSO
    {
        [SerializeField, Tooltip("사각형 타격을 실행하는 Animation Event의 정수 인자입니다.")]
        private int _hitCue = 1;

        public override void OnFrame(int cue)
        {
            if (cue == _hitCue)
                Finish(true);
        }
    }
}
