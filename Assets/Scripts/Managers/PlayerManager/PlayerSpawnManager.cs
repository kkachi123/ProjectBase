namespace ProjectRE
{
using UnityEngine;

public class PlayerSpawnManager : MonoBehaviour
{
    [SerializeField] private PlayerController _playerPrefab;
    [SerializeField] private Transform _playerParent;

    public PlayerController CurrentPlayer { get; private set; }

    // 맵 이동 시 위치와 속도를 함께 초기화하기 위해 생성 시 한 번 받아 둔다.
    private Rigidbody2D _currentBody;
    private GroundPlacement _placement;

    public PlayerController Spawn(Vector3 position)
    {
        ClearCurrentPlayer();
        CurrentPlayer = Instantiate(_playerPrefab, position, Quaternion.identity, _playerParent);
        _currentBody = CurrentPlayer.GetComponent<Rigidbody2D>();
        _placement = new GroundPlacement(CurrentPlayer.GetComponent<Collider2D>());
        MoveCurrentPlayer(position);
        return CurrentPlayer;
    }

    // 최초 상태 진입을 마친 Player 등록.
    public void RegisterCurrentPlayer() => Managers.Instance.Player.RegisterPlayer(CurrentPlayer);

    // 화면이 밝아질 때 떨어지지 않도록 바닥에 닿은 위치에 세운다.
    public void MoveCurrentPlayer(Vector3 position)
    {
        if (CurrentPlayer == null) return;

        position = _placement.Resolve(position);

        // 낙하·대시 중 이동해도 도착 후 이전 속도가 남지 않게 한다.
        if (_currentBody != null)
        {
            _currentBody.position = position;
            _currentBody.linearVelocity = Vector2.zero;
        }
        CurrentPlayer.transform.position = position;
    }

    public void ClearCurrentPlayer()
    {
        if (CurrentPlayer == null) return;

        Managers.Instance.Player.UnregisterPlayer(CurrentPlayer);
        Destroy(CurrentPlayer.gameObject);
        CurrentPlayer = null;
        _currentBody = null;
        _placement = null;
    }
}
}
