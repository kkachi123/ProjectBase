namespace ProjectRE
{
    using UnityEngine;

    /// <summary>떨어지는 속도가 정해진 최고 속도를 넘지 않게 한다.</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class FallSpeedLimiter2D : MonoBehaviour
    {
        private Rigidbody2D _rigidbody;
        private PlayerMotorData _motorData;

        public void Initialize(PlayerMotorData motorData)
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            _motorData = motorData;
        }

        private void FixedUpdate()
        {
            _rigidbody.linearVelocityY = Mathf.Max(_rigidbody.linearVelocityY, -_motorData.maxFallSpeed);
        }
    }
}
