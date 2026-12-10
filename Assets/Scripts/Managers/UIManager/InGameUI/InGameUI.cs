namespace ProjectRE
{
using UnityEngine;

public class InGameUI : MonoBehaviour
{
    [SerializeField] private UIHUD _hud;
    [SerializeField] private UIDialogueController _dialogue;
    [SerializeField] private UINotificationController _notification;

    public UIHUD HUD                         => _hud;
    public UIDialogueController Dialogue     => _dialogue;
    public UINotificationController Notification => _notification;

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
        _hud?.gameObject.SetActive(active);
    }
     
}
}
