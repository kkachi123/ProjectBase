namespace ProjectRE
{
    using UnityEngine;

    /// <summary>Motor 공통 넉백 계약.</summary>
    public interface IAgentMotor2D
    {
        void Knockback(Vector3 direction, float force);
    }
}
