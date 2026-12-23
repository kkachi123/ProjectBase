namespace ProjectRE
{
using UnityEngine;

public class InGameUI : MonoBehaviour
{
    [SerializeField] private GameObject _hud;
    [SerializeField] private UIDialogueController _dialogue;
    [SerializeField] private EndingScreen _ending;
    [SerializeField] private BossHealthBar _bossHealthBar;

    public UIDialogueController Dialogue => _dialogue;
    public EndingScreen Ending => _ending;
    public BossHealthBar BossHealthBar => _bossHealthBar;

    void Awake()
    {
        Managers.Instance.UI.Register(this);
    }

    void OnDestroy()
    {
        if (!Managers.Instance) return;
        Managers.Instance.UI.Unregister();
    }

    public void SetHUDActive(bool active) => _hud.SetActive(active);
}
}
