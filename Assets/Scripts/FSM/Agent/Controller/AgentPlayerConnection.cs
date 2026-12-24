namespace ProjectRE
{
    using System;

    /// <summary>몬스터·보스가 공유하는 Player 연결. 현재 Player를 넘기고 등록·교체 이벤트를 구독한다.</summary>
    internal sealed class AgentPlayerConnection
    {
        private readonly Action<PlayerController> _bindPlayer;

        public AgentPlayerConnection(Action<PlayerController> bindPlayer) => _bindPlayer = bindPlayer;

        public void Connect()
        {
            Managers.Instance.Player.OnPlayerChanged += _bindPlayer;
            _bindPlayer(Managers.Instance.Player.CurrentPlayer);
        }

        public void Disconnect() => Managers.Instance.Player.OnPlayerChanged -= _bindPlayer;
    }
}
