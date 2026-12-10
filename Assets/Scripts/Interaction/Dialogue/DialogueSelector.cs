namespace ProjectRE
{
    using UnityEngine;

    /// <summary>현재 상황에 맞는 대사 데이터를 고른다. 새 조건은 구현 클래스를 추가한다.</summary>
    public abstract class DialogueSelector : MonoBehaviour
    {
        public abstract DialogueDataSO Select();
    }
}
