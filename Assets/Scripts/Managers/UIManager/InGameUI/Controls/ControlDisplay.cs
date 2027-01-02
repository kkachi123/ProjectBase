namespace ProjectRE
{
    using System;
    using UnityEngine;

    /// <summary>지금 입력 방식의 키 모양 묶음을 알려 주고, 바뀌면 알린다.</summary>
    public sealed class ControlDisplay : MonoBehaviour
    {
        [Tooltip("처음에 쓸 묶음입니다.")]
        [SerializeField] private ControlGlyphSet _current;

        public event Action Changed;

        public ControlGlyphSet Current => _current;

        public void Use(ControlGlyphSet glyphs)
        {
            _current = glyphs;
            Changed?.Invoke();
        }
    }
}
