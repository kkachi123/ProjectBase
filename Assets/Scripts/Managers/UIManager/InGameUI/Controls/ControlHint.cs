namespace ProjectRE
{
    using System;
    using UnityEngine;

    /// <summary>알려 줄 조작과 문구. 키 이름은 담지 않는다.</summary>
    [Serializable]
    public struct ControlHint
    {
        public ControlAction Action;
        [Tooltip("키 옆에 보여 줄 문구입니다. 입력 방식에 따라 달라지는 키 이름은 쓰지 않습니다.")]
        public string Text;
    }
}
