namespace ProjectRE
{
    using UnityEngine;
    using UnityEngine.EventSystems;
    using UnityEngine.UI;

    /// <summary>버튼이 선택되거나 눌리면 UI 효과음을 재생한다.</summary>
    [RequireComponent(typeof(Selectable))]
    public class UIButtonSound : MonoBehaviour, ISelectHandler, ISubmitHandler, IPointerClickHandler
    {
        [SerializeField] private SoundCue _selectSound;
        [SerializeField] private SoundCue _confirmSound;

        public void OnSelect(BaseEventData eventData) => Managers.Instance.Sound.Play(_selectSound);
        public void OnSubmit(BaseEventData eventData) => Managers.Instance.Sound.Play(_confirmSound);
        public void OnPointerClick(PointerEventData eventData) => Managers.Instance.Sound.Play(_confirmSound);
    }
}
