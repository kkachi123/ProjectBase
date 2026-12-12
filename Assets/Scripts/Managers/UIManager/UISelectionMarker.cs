namespace ProjectRE
{
    using UnityEngine;
    using UnityEngine.EventSystems;
    using UnityEngine.UI;

    /// <summary>버튼이 선택된 동안 선택 표시 오브젝트를 켠다.</summary>
    [RequireComponent(typeof(Selectable))]
    public sealed class UISelectionMarker : MonoBehaviour, ISelectHandler, IDeselectHandler
    {
        [SerializeField] private GameObject _marker;

        public void OnSelect(BaseEventData eventData) => _marker.SetActive(true);
        public void OnDeselect(BaseEventData eventData) => _marker.SetActive(false);

        // 화면이 꺼진 동안에는 선택 해제 알림을 받지 못하므로, 켜질 때 현재 선택 상태로 맞춘다.
        private void OnEnable() => _marker.SetActive(EventSystem.current != null && EventSystem.current.currentSelectedGameObject == gameObject);
        private void OnDisable() => _marker.SetActive(false);
    }
}
