namespace ProjectRE
{
    using UnityEngine;

    /// <summary>자유 비행 이동 수치.</summary>
    [CreateAssetMenu(fileName = "FlyingMotorData", menuName = "Agent/Flying Motor Data")]
    public class FlyingMotorData : ScriptableObject
    {
        public float knockbackForce = 3f;
        [Tooltip("순찰과 복귀에 사용하는 기본 비행 속도입니다. 추적·후퇴 속도는 행동 SO에서 정합니다.")]
        public float flyMoveSpeed = 3f;
    }
}
