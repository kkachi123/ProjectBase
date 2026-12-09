namespace ProjectRE
{
    using System;

    /// <summary>몬스터·보스가 공유하는 Player 연결. 씬 배치 Player를 우선하고, 없으면 등록·교체 이벤트를 구독한다.</summary>
    internal sealed class AgentPlayerConnection
    {
        private readonly Action<PlayerController> _bindPlayer;
        private TestPlayerManager _playerManager;

        public AgentPlayerConnection(Action<PlayerController> bindPlayer) => _bindPlayer = bindPlayer;

        public void Connect()
        {
            ScenePlayerManager sceneManager = ScenePlayerManager.Instance;
            if (sceneManager != null && sceneManager.Player != null)
            {
                _bindPlayer(sceneManager.Player);
                return;
            }

            _playerManager = Managers.Instance?.Player;
            if (_playerManager == null)
                return;

            _playerManager.OnPlayerChanged += _bindPlayer;
            _bindPlayer(_playerManager.CurrentPlayer);
        }

        public void Disconnect()
        {
            if (_playerManager == null)
                return;

            _playerManager.OnPlayerChanged -= _bindPlayer;
            _playerManager = null;
        }
    }
}
