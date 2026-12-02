namespace ProjectRE
{
    using System;

    /// <summary>씬 배치 Player 우선 연결과 등록 이벤트 구독 관리.</summary>
    internal sealed class MonsterPlayerConnection
    {
        private readonly Action<PlayerController> _bindPlayer;
        private TestPlayerManager _playerManager;

        public MonsterPlayerConnection(Action<PlayerController> bindPlayer) => _bindPlayer = bindPlayer;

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
