using UnityEngine;

namespace MoonArrow.Runtime
{
    public sealed class Ch01CameraFollow : MonoBehaviour
    {
        public Transform Target;
        public Vector3 Offset = new Vector3(0f, 7.6f, -9.2f);
        public Vector3 LookAtOffset = new Vector3(0f, 1.5f, 4.8f);
        public float SmoothSpeed = 6.5f;

        private void LateUpdate()
        {
            if (Target == null) return;
            var desiredPos = Target.position + Offset;
            transform.position = Vector3.Lerp(transform.position, desiredPos, SmoothSpeed * Time.deltaTime);
            var lookTarget = Target.position + LookAtOffset;
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation((lookTarget - transform.position).normalized, Vector3.up),
                SmoothSpeed * Time.deltaTime);
        }
    }
}
