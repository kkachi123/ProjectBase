namespace ProjectRE
{
    using UnityEngine;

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
