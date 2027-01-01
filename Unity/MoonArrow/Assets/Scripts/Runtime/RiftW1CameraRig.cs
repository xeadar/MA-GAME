using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace MoonArrow.Runtime
{
    /// <summary>
    /// Third-person follow camera. Drag the right half of the screen to look around.
    /// </summary>
    public sealed class RiftW1CameraRig : MonoBehaviour
    {
        public Transform Target;
        public float Distance = 11.5f;
        public float Height = 4.4f;
        public float MinPitch = 8f;
        public float MaxPitch = 62f;
        public float LookSensitivity = 0.18f;
        public bool OverheadMode;

        public bool IsLookDragActive { get; private set; }

        private float _yaw = 0f;
        private float _pitch = 22f;
        private Vector2 _lastPointer;
        private bool _dragging;

        public void SnapBehindTarget()
        {
            if (Target == null) return;
            _yaw = Target.eulerAngles.y;
            ApplyFollow(true);
        }

        public void SetPitch(float pitch)
        {
            _pitch = Mathf.Clamp(pitch, MinPitch, MaxPitch);
        }

        public void SetOverhead(bool enabled)
        {
            OverheadMode = enabled;
            var cam = GetComponent<Camera>();
            if (cam == null) return;
            cam.orthographic = enabled;
            if (enabled)
            {
                cam.orthographicSize = 220f;
            }
        }

        private void LateUpdate()
        {
            if (Target == null) return;
            HandleLookDrag();
            if (OverheadMode)
            {
                transform.position = new Vector3(4f, 260f, 12f);
                transform.rotation = Quaternion.Euler(90f, 0f, 0f);
                return;
            }

            ApplyFollow(false);
        }

        private void ApplyFollow(bool snap)
        {
            var rot = Quaternion.Euler(_pitch, _yaw, 0f);
            var desired = Target.position + Vector3.up * Height + rot * (Vector3.back * Distance);
            var lookAt = Target.position + Vector3.up * 1.6f;
            var lookRot = Quaternion.LookRotation((lookAt - desired).normalized, Vector3.up);
            if (snap)
            {
                transform.position = desired;
                transform.rotation = lookRot;
                return;
            }

            transform.position = Vector3.Lerp(transform.position, desired, 1f - Mathf.Exp(-10f * Time.deltaTime));
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation((lookAt - transform.position).normalized, Vector3.up),
                1f - Mathf.Exp(-12f * Time.deltaTime));
        }

        private void HandleLookDrag()
        {
            Vector2? pos = null;
            var pressed = false;
            var released = false;

            var ts = Touchscreen.current;
            if (ts != null)
            {
                var touch = ts.primaryTouch;
                if (touch.press.isPressed || touch.press.wasPressedThisFrame || touch.press.wasReleasedThisFrame)
                {
                    pos = touch.position.ReadValue();
                    pressed = touch.press.wasPressedThisFrame;
                    released = touch.press.wasReleasedThisFrame;
                }
            }
            else if (Mouse.current != null)
            {
                pos = Mouse.current.position.ReadValue();
                pressed = Mouse.current.rightButton.wasPressedThisFrame || Mouse.current.leftButton.wasPressedThisFrame;
                released = Mouse.current.rightButton.wasReleasedThisFrame || Mouse.current.leftButton.wasReleasedThisFrame;
                if (!Mouse.current.rightButton.isPressed && !Mouse.current.leftButton.isPressed && !_dragging)
                {
                    pos = null;
                }
            }

            if (pressed && pos.HasValue && pos.Value.x > Screen.width * 0.48f && !IsPointerOverUi(pos.Value))
            {
                _dragging = true;
                _lastPointer = pos.Value;
            }

            if (_dragging && pos.HasValue)
            {
                var delta = pos.Value - _lastPointer;
                _yaw += delta.x * LookSensitivity;
                _pitch = Mathf.Clamp(_pitch - delta.y * LookSensitivity, MinPitch, MaxPitch);
                _lastPointer = pos.Value;
                IsLookDragActive = true;
            }

            if (released || (pos == null && _dragging && (Touchscreen.current == null || !Touchscreen.current.primaryTouch.press.isPressed)))
            {
                _dragging = false;
                IsLookDragActive = false;
            }
        }

        private static bool IsPointerOverUi(Vector2 screenPos)
        {
            if (EventSystem.current == null) return false;
            var eventData = new PointerEventData(EventSystem.current) { position = screenPos };
            var results = new System.Collections.Generic.List<RaycastResult>();
            EventSystem.current.RaycastAll(eventData, results);
            return results.Count > 0;
        }
    }
}
