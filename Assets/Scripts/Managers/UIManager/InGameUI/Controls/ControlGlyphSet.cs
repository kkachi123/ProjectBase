namespace ProjectRE
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>입력 방식 하나에서 조작마다 보여 줄 키 모양과 글자.</summary>
    [CreateAssetMenu(fileName = "ControlGlyphSet", menuName = "ProjectRE/UI/Control Glyph Set")]
    public sealed class ControlGlyphSet : ScriptableObject
    {
        [Serializable]
        private struct Glyph
        {
            public ControlAction Action;
            [Tooltip("키 하나에 글자 하나씩 넣습니다.")]
            public string[] Labels;
        }

        [Tooltip("글자 뒤에 까는 키 그림입니다.")]
        [SerializeField] private Sprite _keySprite;
        [SerializeField] private Glyph[] _glyphs;

        public Sprite KeySprite => _keySprite;

        public IReadOnlyList<string> GetLabels(ControlAction action) =>
            Array.Find(_glyphs, glyph => glyph.Action == action).Labels;
    }
}
