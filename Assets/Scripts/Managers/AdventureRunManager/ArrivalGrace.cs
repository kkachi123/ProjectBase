namespace ProjectRE
{
    using UnityEngine;

    // 맵 이동·가시 복귀·리스폰으로 도착한 직후 일반 적이 Player를 감지하지 않는 유예 시간을 관리한다.
    public class ArrivalGrace
    {
        private readonly PlayerManager _player;
        private readonly float _duration;

        private PlayerInput _watchedInput;
        private bool _isArriving;
        private float _endTime;

        // 도착 절차가 진행 중이거나 도착 후 유예 시간이 남아 있으면 true.
        public bool IsActive => _isArriving || Time.time < _endTime;

        public ArrivalGrace(PlayerManager player, float duration)
        {
            _player = player;
            _duration = duration;
        }

        // 새로 로드된 적이 화면이 열리기 전에 감지하지 않도록 도착 절차가 시작될 때부터 막는다.
        public void BeginArrival()
        {
            StopWatchingAttack();
            _isArriving = true;
        }

        // Player가 조작을 시작하는 시점부터 유예 시간을 잰다. 먼저 공격하면 바로 끝낸다.
        public void CompleteArrival()
        {
            _isArriving = false;
            _endTime = Time.time + _duration;
            _watchedInput = _player.Input;
            _watchedInput.OnAttackRequested += End;
        }

        private void End()
        {
            StopWatchingAttack();
            _endTime = Time.time;
        }

        private void StopWatchingAttack()
        {
            if (_watchedInput == null) return;

            _watchedInput.OnAttackRequested -= End;
            _watchedInput = null;
        }
    }
}
