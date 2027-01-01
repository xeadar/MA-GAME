using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace MoonArrow.Runtime
{
    /// <summary>
    /// Moves the cube protagonist (無名旅者) via on-screen touch D-pad, tap-to-move,
    /// direct 3D hotspot raycast taps, and Editor WASD/Arrow keys.
    /// </summary>
    public sealed class Ch01PlayerController : MonoBehaviour
    {
        public float MoveSpeed = 6.5f;
        public Vector2 BoundsX = new Vector2(-9.5f, 9.5f);
        public Vector2 BoundsZ = new Vector2(-1.5f, 32.0f);
        public Ch01GreyboxBootstrap Bootstrap;
        public Camera MainCamera;

        public Ch01HotspotInteractable NearestHotspot { get; private set; }

        private Vector2 _dpadInput;
        private Vector3? _tapMoveTarget;
        private Ch01HotspotInteractable _pendingHotspot;
        private readonly List<Ch01HotspotInteractable> _allHotspots = new List<Ch01HotspotInteractable>();

        private void Start()
        {
            if (MainCamera == null) MainCamera = Camera.main;
            if (Bootstrap == null) Bootstrap = FindFirstObjectByType<Ch01GreyboxBootstrap>();
            _allHotspots.Clear();
            _allHotspots.AddRange(FindObjectsByType<Ch01HotspotInteractable>(FindObjectsSortMode.None));
        }

        public void SetDpadInput(Vector2 input)
        {
            _dpadInput = Vector2.ClampMagnitude(input, 1f);
            if (_dpadInput.sqrMagnitude > 0.01f)
            {
                _tapMoveTarget = null;
                _pendingHotspot = null;
            }
        }

        public void NudgeMove(Vector2 direction, float distance = 2.6f)
        {
            if (direction.sqrMagnitude < 0.01f) return;
            var dir = direction.normalized;
            var next = transform.position + new Vector3(dir.x, 0f, dir.y) * distance;
            next.x = Mathf.Clamp(next.x, BoundsX.x, BoundsX.y);
            next.z = Mathf.Clamp(next.z, BoundsZ.x, BoundsZ.y);
            _tapMoveTarget = next;
            _pendingHotspot = null;
        }

        public void WalkToHotspotAndInteract(Ch01HotspotInteractable target)
        {
            if (target == null) return;
            var dist = HorizontalDistance(transform.position, target.transform.position);
            if (dist <= target.InteractRadius)
            {
                Bootstrap?.InteractWithHotspot(target);
            }
            else
            {
                _pendingHotspot = target;
                var toTarget = target.transform.position - transform.position;
                toTarget.y = 0f;
                var stopPos = target.transform.position - toTarget.normalized * Mathf.Min(2.4f, target.InteractRadius * 0.55f);
                stopPos.x = Mathf.Clamp(stopPos.x, BoundsX.x, BoundsX.y);
                stopPos.z = Mathf.Clamp(stopPos.z, BoundsZ.x, BoundsZ.y);
                stopPos.y = transform.position.y;
                _tapMoveTarget = stopPos;
            }
        }

        public void InteractNearest()
        {
            if (NearestHotspot != null)
            {
                Bootstrap?.InteractWithHotspot(NearestHotspot);
            }
        }

        private void Update()
        {
            HandlePointerTap();
            UpdateMovement();
            UpdateNearestHotspot();
            Bootstrap?.SyncZoneFromPlayerZ(transform.position.z);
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
                pointerId = -1;
            }

            if (!tapScreenPos.HasValue) return;
            if (IsPointerOverUi(tapScreenPos.Value, pointerId)) return;
            if (MainCamera == null) MainCamera = Camera.main;
            if (MainCamera == null) return;

            var ray = MainCamera.ScreenPointToRay(tapScreenPos.Value);
            var hits = Physics.RaycastAll(ray, 120f);
            if (hits == null || hits.Length == 0) return;

            // Prioritize hitting a hotspot collider first.
            Ch01HotspotInteractable hitHotspot = null;
            var bestHotspotDist = float.MaxValue;
            Vector3? groundPoint = null;

            foreach (var hit in hits)
            {
                var interactable = hit.collider.GetComponentInParent<Ch01HotspotInteractable>();
                if (interactable != null && hit.distance < bestHotspotDist)
                {
                    bestHotspotDist = hit.distance;
                    hitHotspot = interactable;
                }
                else if (hit.collider.gameObject.name.Contains("Ground"))
                {
                    groundPoint = hit.point;
                }
            }

            if (hitHotspot != null)
            {
                WalkToHotspotAndInteract(hitHotspot);
            }
            else if (groundPoint.HasValue)
            {
                var dest = groundPoint.Value;
                dest.x = Mathf.Clamp(dest.x, BoundsX.x, BoundsX.y);
                dest.z = Mathf.Clamp(dest.z, BoundsZ.x, BoundsZ.y);
                dest.y = transform.position.y;
                _tapMoveTarget = dest;
                _pendingHotspot = null;
            }
        }

        private static bool IsPointerOverUi(Vector2 screenPos, int pointerId)
        {
            if (EventSystem.current == null) return false;
            var eventData = new PointerEventData(EventSystem.current) { position = screenPos };
            var results = new List<RaycastResult>();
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
                if (kb.eKey.wasPressedThisFrame) InteractNearest();
            }

            var directInput = _dpadInput.sqrMagnitude > 0.01f ? _dpadInput : kbInput;
            if (directInput.sqrMagnitude > 0.01f)
            {
                _tapMoveTarget = null;
                _pendingHotspot = null;
                var dir = new Vector3(directInput.x, 0f, directInput.y).normalized;
                MoveBy(dir * (MoveSpeed * Time.deltaTime));
                return;
            }

            if (_tapMoveTarget.HasValue)
            {
                var diff = _tapMoveTarget.Value - transform.position;
                diff.y = 0f;
                var dist = diff.magnitude;
                if (dist <= 0.25f)
                {
                    _tapMoveTarget = null;
                    if (_pendingHotspot != null)
                    {
                        var target = _pendingHotspot;
                        _pendingHotspot = null;
                        Bootstrap?.InteractWithHotspot(target);
                    }
                }
                else
                {
                    var step = Mathf.Min(dist, MoveSpeed * Time.deltaTime);
                    MoveBy(diff.normalized * step);
                }
            }
        }

        private void MoveBy(Vector3 delta)
        {
            var pos = transform.position + delta;
            pos.x = Mathf.Clamp(pos.x, BoundsX.x, BoundsX.y);
            pos.z = Mathf.Clamp(pos.z, BoundsZ.x, BoundsZ.y);
            transform.position = pos;

            var flat = new Vector3(delta.x, 0f, delta.z);
            if (flat.sqrMagnitude > 0.0001f)
            {
                var targetRot = Quaternion.LookRotation(flat.normalized, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 12f);
            }
        }

        private void UpdateNearestHotspot()
        {
            Ch01HotspotInteractable best = null;
            var bestDist = float.MaxValue;
            foreach (var h in _allHotspots)
            {
                if (h == null || !h.gameObject.activeInHierarchy) continue;
                var d = HorizontalDistance(transform.position, h.transform.position);
                var within = d <= h.InteractRadius;
                h.SetHighlighted(false);
                if (within && d < bestDist)
                {
                    bestDist = d;
                    best = h;
                }
            }

            if (best != null)
            {
                best.SetHighlighted(true);
            }
            NearestHotspot = best;
        }

        private static float HorizontalDistance(Vector3 a, Vector3 b)
        {
            var dx = a.x - b.x;
            var dz = a.z - b.z;
            return Mathf.Sqrt(dx * dx + dz * dz);
        }
    }
}
