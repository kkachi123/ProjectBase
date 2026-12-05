namespace ProjectRE
{
    using UnityEngine;

    /// <summary>Cleave 타격 Cue에서 사각형 피해를 한 번 적용하고 회복 가능 상태로 전환한다.</summary>
    [CreateAssetMenu(menuName = "Boss/Demon Slime/Cleave")]
    public sealed class DemonSlimeCleaveSO : DemonSlimeAttackSO
    {
        internal override void OnFrame(int cue)
        {
            if (cue == (int)DemonSlimeAnimationCue.CleaveHit)
                Finish(true);
        }
    }
}
