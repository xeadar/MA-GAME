using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace MoonArrow.Runtime
{
    /// <summary>
    /// Walks the unnamed traveler through the W1 whitebox with CharacterController,
    /// on-screen D-pad, tap-to-move, and Editor WASD.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class RiftW1PlayerController : MonoBehaviour
    {
        public float MoveSpeed = 7.2f;
        public float Gravity = -24f;
        public Camera MainCamera;
        public RiftW1CameraRig CameraRig;

        public bool CrossedBrokenMirror { get; private set; }
        public bool StoppedByBarrier { get; private set; }

        private CharacterController _controller;
        private Vector2 _dpadInput;
        private Vector3? _tapMoveTarget;
        private float _verticalVelocity;
        private Vector3 _lastPosition;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            _lastPosition = transform.position;
        }

        private void Start()
        {
            if (MainCamera == null) MainCamera = Camera.main;
            if (CameraRig == null) CameraRig = FindFirstObjectByType<RiftW1CameraRig>();
        }

        public void SetDpadInput(Vector2 input)
        {
            _dpadInput = Vector2.ClampMagnitude(input, 1f);
            if (_dpadInput.sqrMagnitude > 0.01f)
            {
                _tapMoveTarget = null;
            }
        }

        public void MarkCrossedBrokenMirror()
        {
            CrossedBrokenMirror = true;
            _tapMoveTarget = null;
        }

        public void Teleport(Vector3 position)
        {
            if (_controller == null) _controller = GetComponent<CharacterController>();
            _controller.enabled = false;
            transform.position = position;
            _controller.enabled = true;
            _verticalVelocity = 0f;
            _tapMoveTarget = null;
            _lastPosition = position;
        }

        public void Face(Vector3 worldTarget)
        {
            var delta = worldTarget - transform.position;
            delta.y = 0f;
            if (delta.sqrMagnitude < 0.001f) return;
            transform.rotation = Quaternion.LookRotation(delta.normalized, Vector3.up);
        }

        private void Update()
        {
            HandlePointerTap();
            UpdateMovement();
        }

        private void HandlePointerTap()
        {
            Vector2? tapScreenPos = null;
            var pointerId = -1;

            var ts = Touchscreen.current;
            if (ts != null && ts.primaryTouch.press.wasPressedThisFrame)
            {
                tapScreenPos = ts.primaryTouch.position.ReadValue();
                pointerId = ts.primaryTouch.touchId.ReadValue();
            }
            else if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                tapScreenPos = Mouse.current.position.ReadValue();
            }

            if (!tapScreenPos.HasValue) return;
            if (IsPointerOverUi(tapScreenPos.Value, pointerId)) return;
            if (CameraRig != null && CameraRig.IsLookDragActive) return;
            if (MainCamera == null) MainCamera = Camera.main;
            if (MainCamera == null) return;

            var ray = MainCamera.ScreenPointToRay(tapScreenPos.Value);
            if (Physics.Raycast(ray, out var hit, 240f) && hit.collider != null
                && hit.collider.GetComponentInParent<RiftW1PlayerController>() == null)
            {
                _tapMoveTarget = hit.point;
            }
        }

        private static bool IsPointerOverUi(Vector2 screenPos, int pointerId)
        {
            if (EventSystem.current == null) return false;
            var eventData = new PointerEventData(EventSystem.current) { position = screenPos };
            var results = new System.Collections.Generic.List<RaycastResult>();
            EventSystem.current.RaycastAll(eventData, results);
            return results.Count > 0;
        }

        private void UpdateMovement()
        {
            var kbInput = Vector2.zero;
            var kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) kbInput.y += 1f;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) kbInput.y -= 1f;
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) kbInput.x -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) kbInput.x += 1f;
            }

            var directInput = _dpadInput.sqrMagnitude > 0.01f ? _dpadInput : kbInput;
            Vector3 planar = Vector3.zero;
            if (directInput.sqrMagnitude > 0.01f)
            {
                _tapMoveTarget = null;
                planar = CameraRelative(directInput) * MoveSpeed;
            }
            else if (_tapMoveTarget.HasValue)
            {
                var diff = _tapMoveTarget.Value - transform.position;
                diff.y = 0f;
                if (diff.magnitude <= 0.35f)
                {
                    _tapMoveTarget = null;
                }
                else
                {
                    planar = diff.normalized * MoveSpeed;
                }
            }

            if (_controller.isGrounded && _verticalVelocity < 0f)
            {
                _verticalVelocity = -2f;
            }
            _verticalVelocity += Gravity * Time.deltaTime;

            var before = transform.position;
            var motion = (planar + Vector3.up * _verticalVelocity) * Time.deltaTime;
            var flags = _controller.Move(motion);
            var after = transform.position;

            StoppedByBarrier = false;
            if (planar.sqrMagnitude > 0.01f && after.y <= RiftW1Layout.LowerLayerMaxY)
            {
                var intended = before + new Vector3(planar.x, 0f, planar.z) * Time.deltaTime;
                var moved = Vector3.Distance(
                    new Vector3(before.x, 0f, before.z),
                    new Vector3(after.x, 0f, after.z));
                if (!RiftW1Layout.IsInsideLowerBarrier(intended) || moved < 0.001f)
                {
                    if (!RiftW1Layout.IsInsideLowerBarrier(after + planar.normalized * 0.6f)
                        || (flags & CollisionFlags.Sides) != 0)
                    {
                        StoppedByBarrier = !RiftW1Layout.IsInsideLowerBarrier(after + planar.normalized * 0.8f);
                    }
                }
            }

            var flat = new Vector3(planar.x, 0f, planar.z);
            if (flat.sqrMagnitude > 0.0001f)
            {
                var targetRot = Quaternion.LookRotation(flat.normalized, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 12f);
            }

            _lastPosition = after;
        }

        private Vector3 CameraRelative(Vector2 input)
        {
            var cam = MainCamera != null ? MainCamera.transform : transform;
            var forward = cam.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.001f) forward = Vector3.forward;
            forward.Normalize();
            var right = cam.right;
            right.y = 0f;
            right.Normalize();
            return (forward * input.y + right * input.x).normalized;
        }
    }
}
