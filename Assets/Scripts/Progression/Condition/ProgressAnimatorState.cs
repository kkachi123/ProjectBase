namespace ProjectRE
{
    using UnityEngine;

    /// <summary>진행 조건 결과를 Animator의 bool 값으로 전달한다. 맵에 들어올 때 이미 만족했으면 바뀌는 모션 없이 끝난 모습으로 맞춘다.</summary>
    public sealed class ProgressAnimatorState : ProgressReaction
    {
        [SerializeField] private Animator _animator;
        [Tooltip("조건 결과를 넣을 Animator의 bool 파라미터 이름입니다.")]
        [SerializeField] private string _parameter;

        private bool _isPlaced;

        protected override void Apply(bool isMet)
        {
            _animator.SetBool(_parameter, isMet);
            if (!_isPlaced && isMet)
                SkipToEnd();

            _isPlaced = true;
        }

        // 첫 갱신에서 조건을 만족한 상태로 넘어가고, 다음 갱신에서 그 모션의 끝까지 진행한다.
        private void SkipToEnd()
        {
            _animator.Update(0f);
            _animator.Update(_animator.GetCurrentAnimatorStateInfo(0).length);
        }
    }
}
