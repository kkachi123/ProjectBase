namespace ProjectRE
{
    using TMPro;
    using UnityEngine;

    /// <summary>빌드 버전(Player Settings의 Version)을 글자로 표시한다.</summary>
    [RequireComponent(typeof(TMP_Text))]
    public sealed class VersionLabel : MonoBehaviour
    {
        private void Awake() => GetComponent<TMP_Text>().text = $"v{Application.version}";
    }
}
