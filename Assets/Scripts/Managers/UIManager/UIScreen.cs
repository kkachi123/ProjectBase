namespace ProjectRE
{
    using UnityEngine;

    public abstract class UIScreen : MonoBehaviour
    {
        public virtual void OnEnter()
        {
            gameObject.SetActive(true);
        }

        public virtual void OnExit()
        {
            gameObject.SetActive(false);
        }

        public virtual void OnPause()
        {
            gameObject.SetActive(false);
        }

        public virtual void OnResume()
        {
            gameObject.SetActive(true);
        }

        // 방향키·Enter로 조작하도록 지정한 버튼을 선택한다.
        protected static void Select(UnityEngine.UI.Selectable selectable)
        {
            UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(selectable.gameObject);
        }
    }
}
