namespace ProjectRE
{
using UnityEngine;

public class InGameUI : MonoBehaviour
{
    [SerializeField] private GameObject _hud;
    [SerializeField] private UIDialogueController _dialogue;
    [SerializeField] private UINotificationController _notification;
    [SerializeField] private EndingScreen _ending;
    [SerializeField] private BossHealthBar _bossHealthBar;

    public UIDialogueController Dialogue     => _dialogue;
    public UINotificationController Notification => _notification;
    public EndingScreen Ending => _ending;
    public BossHealthBar BossHealthBar => _bossHealthBar;

    private GameManager _game;

    void Awake()
    {
        _game = Managers.Instance.Game;
        Managers.Instance.UI.Register(this);
    }

    void OnDestroy()
    {
        if (!Managers.Instance) return;
        Managers.Instance.UI.Unregister();
    }

    public void SetHUDActive(bool active)
    {
        if (active) _game.Resume();
        else _game.Pause();
        _hud.SetActive(active);
    }
     
}
}
