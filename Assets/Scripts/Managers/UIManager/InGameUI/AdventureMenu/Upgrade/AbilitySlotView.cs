namespace ProjectRE
{
    using TMPro;
    using UnityEngine;

    /// <summary>능력 하나를 얻었으면 그림과 이름을, 아니면 그림자와 `?`를 보여준다.</summary>
    public sealed class AbilitySlotView : MonoBehaviour
    {
        [SerializeField] private AbilityDefinition _ability;
        [SerializeField] private GameObject _locked;
        [SerializeField] private UpgradeReveal _unlocked;
        [SerializeField] private TextMeshProUGUI _nameText;

        private bool _isUnlocked;

        public void Show(IAbilityQuery abilities, bool revealNew)
        {
            bool wasUnlocked = _isUnlocked;
            _isUnlocked = abilities.IsUnlocked(_ability);
            _locked.SetActive(!_isUnlocked);
            _nameText.text = _ability.DisplayName;

            if (!_isUnlocked) _unlocked.Hide();
            else if (revealNew && !wasUnlocked) _unlocked.Reveal();
            else _unlocked.Show();
        }
    }
}
