using System.Collections.Generic;
using MoonArrow.Engine.Combat;
using UnityEngine;

namespace MoonArrow.Runtime
{
    /// <summary>
    /// 骨原與鏡壁共用的簡單 3D 佔位：旅者與同一個敵人。
    /// 第三人稱鏡頭、呼吸晃動、攻擊回饋、Break 與粒子消散。
    /// </summary>
    public sealed class CombatPlaceholderStage : MonoBehaviour
    {
        public static readonly Vector3 StageOrigin = new Vector3(0f, 0f, 220f);

        private GameObject _root;
        private Transform _traveler;
        private Transform _foe;
        private Transform _weapon;
        private Transform _foeHead;
        private Renderer _foeRenderer;
        private Renderer _travelerRenderer;
        private readonly List<Renderer> _hiddenWorld = new List<Renderer>();
        private readonly List<Mover> _movers = new List<Mover>();
        private static readonly Color TravelerColor = new Color(0.55f, 0.72f, 0.86f);
        private static readonly Color FoeColor = new Color(0.62f, 0.28f, 0.24f);
        private static readonly Color BreakColor = new Color(0.92f, 0.78f, 0.28f);
        private static readonly Color FlashColor = Color.white;
        private Vector3 _travelerHome;
        private Vector3 _foeHome;
        private Quaternion _travelerHomeRot;
        private Quaternion _foeHomeRot;
        private float _attackT = -1f;
        private float _recoilT = -1f;
        private float _flashT = -1f;
        private float _windup;
        private float _strikeT = -1f;
        private float _breakT = -1f;
        private float _dissolveT = -1f;
        private float _cardT = -1f;
        private bool _breaking;
        private bool _dissolving;
        private CombatPhase _phase = CombatPhase.Fighting;

        private struct Mover
        {
            public Transform Transform;
            public Vector3 From;
            public Vector3 To;
            public float Age;
            public float Life;
            public Vector3 Spin;
        }

        public Transform Traveler => _traveler;
        public Transform Foe => _foe;
        public bool DissolveFinished => _dissolving && _dissolveT >= 1.15f;

        public Vector3 FocusPoint
        {
            get
            {
                Ensure();
                return StageOrigin + new Vector3(0.2f, 1.2f, 0.4f);
            }
        }

        public Vector3 EnemyHeadPoint
        {
            get
            {
                Ensure();
                return _foe != null ? _foe.position + Vector3.up * 1.35f : FocusPoint;
            }
        }

        public void Show(bool visible, CombatPhase phase)
        {
            Ensure();
            _phase = phase;
            if (visible && !_root.activeSelf)
            {
                ResetPose();
            }

            _root.SetActive(visible);
            if (visible) HideWorld();
            else RestoreWorld();
            if (!visible) return;
            _breaking = phase == CombatPhase.Break;
            ApplyFoeColor();
        }

        public void FrameCombatCamera(Camera cam)
        {
            if (cam == null) return;
            Ensure();
            cam.enabled = true;
            cam.orthographic = false;
            cam.fieldOfView = 54f;
            cam.nearClipPlane = 0.08f;
            var traveler = _traveler.position;
            var foe = _foe.position;
            var sway = Mathf.Sin(Time.unscaledTime * 1.15f) * 0.05f;
            var bob = Mathf.Sin(Time.unscaledTime * 1.7f) * 0.035f;
            var camPos = traveler + new Vector3(-1.85f + sway, 0.42f + bob, -5.35f);
            var lookAt = foe + new Vector3(0.15f, 1.35f, 0f);
            cam.transform.position = camPos;
            cam.transform.rotation = Quaternion.LookRotation((lookAt - camPos).normalized, Vector3.up);
        }

        public void FrameMapCamera(Camera cam)
        {
            if (cam == null) return;
            RestoreWorld();
            cam.enabled = true;
            cam.orthographic = false;
            cam.fieldOfView = 48f;
            cam.nearClipPlane = 0.1f;
            var mid = (RiftW1Layout.Site1BonePlain + RiftW1Layout.Site2MirrorWall) * 0.5f;
            var sway = Mathf.Sin(Time.unscaledTime * 0.35f) * 0.4f;
            cam.transform.position = mid + new Vector3(sway, 26f, -20f);
            cam.transform.LookAt(mid + Vector3.up * 1.2f);
        }

        public void FrameStoryCamera(Camera cam, string shotId, float shotTime)
        {
            if (cam == null) return;
            RestoreWorld();
            if (_root != null) _root.SetActive(false);
            cam.enabled = true;
            cam.orthographic = false;
            cam.fieldOfView = 50f;
            cam.nearClipPlane = 0.1f;
            var t = Mathf.Clamp01(shotTime / 8f);
            Vector3 from;
            Vector3 to;
            Vector3 lookFrom;
            Vector3 lookTo;
            switch (shotId)
            {
                case "cg1":
                    from = RiftW1Layout.Site1BonePlain + new Vector3(0f, 3.2f, -9f);
                    to = RiftW1Layout.Site1BonePlain + new Vector3(0.4f, 6.4f, -6.2f);
                    lookFrom = RiftW1Layout.Site1BonePlain + new Vector3(0f, 8f, 4f);
                    lookTo = RiftW1Layout.Site1BonePlain + new Vector3(0f, 11f, 6f);
                    break;
                case "cg2":
                    from = RiftW1Layout.Site1BonePlain + new Vector3(-2.4f, 1.15f, -4.2f);
                    to = RiftW1Layout.Site1BonePlain + new Vector3(-1.1f, 1.45f, -2.4f);
                    lookFrom = RiftW1Layout.Site1BonePlain + new Vector3(1.6f, 1.3f, 3.5f);
                    lookTo = RiftW1Layout.Site1BonePlain + new Vector3(2.2f, 1.8f, 5.2f);
                    break;
                case "cg3":
                    from = RiftW1Layout.Site1BonePlain + new Vector3(4.5f, 2.1f, -3.2f);
                    to = RiftW1Layout.Site1BonePlain + new Vector3(-3.8f, 1.8f, 1.4f);
                    lookFrom = RiftW1Layout.Site1BonePlain + new Vector3(0f, 1.6f, 4f);
                    lookTo = RiftW1Layout.Site1BonePlain + new Vector3(-1.5f, 1.4f, 6f);
                    break;
                case "cg4":
                    from = RiftW1Layout.Site2MirrorWall + new Vector3(3.2f, 2.4f, -8.5f);
                    to = RiftW1Layout.Site2MirrorWall + new Vector3(1.4f, 2.1f, -5.2f);
                    lookFrom = RiftW1Layout.Site2MirrorWall + new Vector3(0f, 2.2f, 2f);
                    lookTo = RiftW1Layout.Site2MirrorWall + new Vector3(0f, 2.6f, 3.4f);
                    break;
                case "cg5":
                    from = RiftW1Layout.Site2MirrorWall + new Vector3(-1.2f, 1.8f, -4.4f);
                    to = RiftW1Layout.Site2MirrorWall + new Vector3(-2.6f, 2.6f, -7.2f);
                    lookFrom = RiftW1Layout.Site2MirrorWall + new Vector3(0.4f, 1.7f, 1.5f);
                    lookTo = RiftW1Layout.Site2MirrorWall + new Vector3(0.2f, 2.1f, 2.2f);
                    break;
                default:
                    from = RiftW1Layout.Site1BonePlain + new Vector3(0f, 4.5f, -10f);
                    to = RiftW1Layout.Site1BonePlain + new Vector3(0f, 5.2f, -8f);
                    lookFrom = RiftW1Layout.Site1BonePlain + Vector3.up * 2f;
                    lookTo = lookFrom;
                    break;
            }

            var pos = Vector3.Lerp(from, to, t);
            var look = Vector3.Lerp(lookFrom, lookTo, t);
            cam.transform.position = pos;
            cam.transform.rotation = Quaternion.LookRotation((look - pos).normalized, Vector3.up);
        }

        public void PlayBasicAttack()
        {
            Ensure();
            _attackT = 0f;
            _recoilT = 0f;
            _flashT = 0f;
        }

        public void PlayCardCast()
        {
            Ensure();
            _cardT = 0f;
            _recoilT = 0f;
            _flashT = 0f;
        }

        public void PlayEnemyStrike()
        {
            Ensure();
            _strikeT = 0f;
        }

        public void PlayBreak()
        {
            Ensure();
            _breaking = true;
            _breakT = 0f;
            SpawnBurst(_foe.position + Vector3.up * 0.8f, BreakColor, 18, 2.4f);
        }

        public void PlayOrbFlight(int count)
        {
            Ensure();
            var n = Mathf.Clamp(count, 1, 4);
            for (var i = 0; i < n; i++)
            {
                var from = _foe.position + new Vector3(Random.Range(-0.3f, 0.3f), 0.8f + i * 0.12f, 0f);
                var to = _traveler.position + new Vector3(-1.4f, -0.4f, -0.8f);
                SpawnMover(from, to, new Color(0.72f, 0.86f, 1f), 0.18f, 0.55f);
            }
        }

        public void BeginDissolve()
        {
            Ensure();
            _dissolving = true;
            _dissolveT = 0f;
            SpawnBurst(_foe.position + Vector3.up * 0.9f, FoeColor, 28, 1.8f);
        }

        public void ResetPresentation()
        {
            _dissolving = false;
            _dissolveT = -1f;
            _breaking = false;
            ResetPose();
        }

        private void Update()
        {
            if (_root == null || !_root.activeSelf) return;
            var dt = Time.unscaledDeltaTime;
            TickIdle(dt);
            TickAttack(dt);
            TickEnemy(dt);
            TickBreak(dt);
            TickDissolve(dt);
            TickMovers(dt);
        }

        private void TickIdle(float dt)
        {
            if (_traveler == null || _foe == null) return;
            var breath = Mathf.Sin(Time.unscaledTime * 2.1f) * 0.035f;
            if (_attackT < 0f)
            {
                _traveler.position = _travelerHome + Vector3.up * breath;
                _traveler.rotation = _travelerHomeRot * Quaternion.Euler(0f, Mathf.Sin(Time.unscaledTime * 0.8f) * 4f, 0f);
            }

            if (_strikeT < 0f && _recoilT < 0f && !_dissolving)
            {
                var foeBreath = Mathf.Sin(Time.unscaledTime * 1.6f + 0.7f) * 0.03f;
                var headDrop = _breaking ? 0.42f : 0f;
                _foe.position = _foeHome + Vector3.up * (foeBreath - headDrop);
                var lean = _breaking ? 32f : Mathf.Sin(Time.unscaledTime * 0.9f) * 3f;
                _foe.rotation = _foeHomeRot * Quaternion.Euler(lean, 0f, 0f);
                if (_foeHead != null)
                {
                    _foeHead.localPosition = _breaking
                        ? new Vector3(0f, 0.38f, 0.42f)
                        : new Vector3(0f, 0.62f, 0.15f);
                    _foeHead.localRotation = _breaking ? Quaternion.Euler(28f, 0f, 0f) : Quaternion.identity;
                }
            }
        }

        private void TickAttack(float dt)
        {
            if (_attackT >= 0f)
            {
                _attackT += dt;
                var u = Mathf.Clamp01(_attackT / 0.38f);
                var lunge = Mathf.Sin(u * Mathf.PI);
                _traveler.position = _travelerHome + _traveler.forward * (lunge * 0.85f) + Vector3.up * (lunge * 0.08f);
                _traveler.rotation = _travelerHomeRot * Quaternion.Euler(0f, lunge * 55f, lunge * -12f);
                if (_weapon != null)
                {
                    _weapon.localRotation = Quaternion.Euler(0f, 0f, -20f + lunge * 110f);
                }

                if (_attackT >= 0.38f)
                {
                    _attackT = -1f;
                    if (_weapon != null) _weapon.localRotation = Quaternion.Euler(0f, 0f, -20f);
                }
            }

            if (_cardT >= 0f)
            {
                _cardT += dt;
                var u = Mathf.Clamp01(_cardT / 0.42f);
                var pulse = Mathf.Sin(u * Mathf.PI);
                _traveler.localScale = new Vector3(0.9f, 1.1f, 0.9f) * (1f + pulse * 0.12f);
                if (_cardT >= 0.42f)
                {
                    _cardT = -1f;
                    _traveler.localScale = new Vector3(0.9f, 1.1f, 0.9f);
                    SpawnBurst(_foe.position + Vector3.up, new Color(0.55f, 0.78f, 1f), 12, 2.1f);
                }
            }

            if (_flashT >= 0f)
            {
                _flashT += dt;
                if (_foeRenderer != null)
                {
                    var flash = _flashT < 0.08f;
                    SetColor(_foeRenderer, flash ? FlashColor : CurrentFoeColor());
                }

                if (_flashT >= 0.16f) _flashT = -1f;
            }

            if (_recoilT >= 0f)
            {
                _recoilT += dt;
                var u = Mathf.Clamp01(_recoilT / 0.28f);
                var kick = Mathf.Sin(u * Mathf.PI);
                _foe.position = _foeHome + _foe.forward * (kick * 0.45f) + Vector3.up * (kick * 0.06f);
                if (_recoilT >= 0.28f) _recoilT = -1f;
            }
        }

        private void TickEnemy(float dt)
        {
            if (_phase != CombatPhase.Fighting)
            {
                _windup = 0f;
                return;
            }

            if (_strikeT >= 0f)
            {
                _strikeT += dt;
                var u = Mathf.Clamp01(_strikeT / 0.32f);
                var lunge = Mathf.Sin(u * Mathf.PI);
                _foe.position = _foeHome - _foe.forward * (lunge * 0.7f);
                if (_travelerRenderer != null && _strikeT > 0.12f && _strikeT < 0.2f)
                {
                    SetColor(_travelerRenderer, FlashColor);
                }
                else if (_travelerRenderer != null)
                {
                    SetColor(_travelerRenderer, TravelerColor);
                }

                if (_strikeT >= 0.32f) _strikeT = -1f;
                return;
            }

            if (_windup > 0f)
            {
                _foe.position = _foeHome + Vector3.up * 0.08f - _foe.forward * 0.18f;
                _foe.rotation = _foeHomeRot * Quaternion.Euler(-12f, 0f, 0f);
            }
        }

        public void SetEnemyWindup(bool winding)
        {
            _windup = winding ? 1f : 0f;
        }

        private void TickBreak(float dt)
        {
            if (_breakT < 0f) return;
            _breakT += dt;
            if (_breakT >= 0.6f) _breakT = -1f;
        }

        private void TickDissolve(float dt)
        {
            if (!_dissolving || _foe == null) return;
            _dissolveT += dt;
            var u = Mathf.Clamp01(_dissolveT / 1.1f);
            _foe.localScale = Vector3.Lerp(new Vector3(1.4f, 2.2f, 1.4f), Vector3.one * 0.05f, u);
            if (_foeRenderer != null)
            {
                var c = CurrentFoeColor();
                c.a = 1f - u;
                SetColor(_foeRenderer, c);
            }
        }

        private void TickMovers(float dt)
        {
            for (var i = _movers.Count - 1; i >= 0; i--)
            {
                var mover = _movers[i];
                if (mover.Transform == null)
                {
                    _movers.RemoveAt(i);
                    continue;
                }

                mover.Age += dt;
                var u = Mathf.Clamp01(mover.Age / mover.Life);
                mover.Transform.position = Vector3.Lerp(mover.From, mover.To, u * u * (3f - 2f * u));
                mover.Transform.Rotate(mover.Spin * dt, Space.World);
                var scale = Mathf.Lerp(0.18f, 0.04f, u);
                mover.Transform.localScale = Vector3.one * scale;
                _movers[i] = mover;
                if (mover.Age >= mover.Life)
                {
                    Destroy(mover.Transform.gameObject);
                    _movers.RemoveAt(i);
                }
            }
        }

        private void Ensure()
        {
            if (_root != null) return;
            _root = new GameObject("CombatPlaceholderStage");
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "CombatGround";
            ground.transform.SetParent(_root.transform, false);
            ground.transform.position = StageOrigin;
            ground.transform.localScale = new Vector3(1.8f, 1f, 1.8f);
            Tint(ground.GetComponent<Renderer>(), new Color(0.28f, 0.30f, 0.32f));

            _travelerHome = StageOrigin + new Vector3(0.95f, 1.1f, -1.35f);
            _foeHome = StageOrigin + new Vector3(0.05f, 1.15f, 2.35f);
            var traveler = CreateFigure(_root.transform, "TravelerPlaceholder", _travelerHome, TravelerColor, PrimitiveType.Capsule);
            _traveler = traveler.transform;
            _traveler.rotation = Quaternion.LookRotation((_foeHome - _travelerHome).normalized, Vector3.up);
            _travelerHomeRot = _traveler.rotation;
            _travelerRenderer = traveler.GetComponent<Renderer>();

            var weapon = GameObject.CreatePrimitive(PrimitiveType.Cube);
            weapon.name = "TravelerWeapon";
            weapon.transform.SetParent(_traveler, false);
            weapon.transform.localPosition = new Vector3(0.55f, 0.15f, 0.35f);
            weapon.transform.localScale = new Vector3(0.12f, 0.12f, 1.15f);
            weapon.transform.localRotation = Quaternion.Euler(0f, 0f, -20f);
            Tint(weapon.GetComponent<Renderer>(), new Color(0.82f, 0.84f, 0.88f));
            _weapon = weapon.transform;

            var foe = CreateFigure(_root.transform, "FoePlaceholder", _foeHome, FoeColor, PrimitiveType.Cube);
            _foe = foe.transform;
            _foe.rotation = Quaternion.LookRotation((_travelerHome - _foeHome).normalized, Vector3.up);
            _foeHomeRot = _foe.rotation;
            _foeRenderer = foe.GetComponent<Renderer>();

            var head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.name = "FoeHead";
            head.transform.SetParent(_foe, false);
            head.transform.localPosition = new Vector3(0f, 0.62f, 0.15f);
            head.transform.localScale = new Vector3(0.55f, 0.38f, 0.55f);
            Tint(head.GetComponent<Renderer>(), FoeColor);
            _foeHead = head.transform;
            _root.SetActive(false);
        }

        private void ResetPose()
        {
            if (_traveler == null || _foe == null) return;
            _traveler.position = _travelerHome;
            _traveler.rotation = _travelerHomeRot;
            _traveler.localScale = new Vector3(0.9f, 1.1f, 0.9f);
            _foe.position = _foeHome;
            _foe.rotation = _foeHomeRot;
            _foe.localScale = new Vector3(1.4f, 2.2f, 1.4f);
            _attackT = -1f;
            _recoilT = -1f;
            _flashT = -1f;
            _strikeT = -1f;
            _cardT = -1f;
            _dissolving = false;
            _dissolveT = -1f;
            ApplyFoeColor();
            if (_travelerRenderer != null) SetColor(_travelerRenderer, TravelerColor);
        }

        private void HideWorld()
        {
            if (_hiddenWorld.Count > 0) return;
            foreach (var renderer in FindObjectsByType<Renderer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
            {
                if (renderer == null) continue;
                if (_root != null && renderer.transform.IsChildOf(_root.transform)) continue;
                if (!renderer.enabled) continue;
                renderer.enabled = false;
                _hiddenWorld.Add(renderer);
            }
        }

        private void RestoreWorld()
        {
            foreach (var renderer in _hiddenWorld)
            {
                if (renderer != null) renderer.enabled = true;
            }

            _hiddenWorld.Clear();
        }

        private void ApplyFoeColor()
        {
            if (_foeRenderer == null) return;
            SetColor(_foeRenderer, CurrentFoeColor());
            if (_foeHead != null)
            {
                var headRenderer = _foeHead.GetComponent<Renderer>();
                if (headRenderer != null) SetColor(headRenderer, CurrentFoeColor());
            }
        }

        private Color CurrentFoeColor()
        {
            return _breaking || _phase == CombatPhase.Break ? BreakColor : FoeColor;
        }

        private void SpawnBurst(Vector3 origin, Color color, int count, float speed)
        {
            for (var i = 0; i < count; i++)
            {
                var dir = Random.onUnitSphere;
                dir.y = Mathf.Abs(dir.y);
                SpawnMover(origin, origin + dir * speed, color, 0.16f, 0.5f + Random.Range(0f, 0.25f));
            }
        }

        private void SpawnMover(Vector3 from, Vector3 to, Color color, float size, float life)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "CombatFx";
            go.transform.SetParent(_root.transform, true);
            go.transform.position = from;
            go.transform.localScale = Vector3.one * size;
            var collider = go.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            Tint(go.GetComponent<Renderer>(), color);
            _movers.Add(new Mover
            {
                Transform = go.transform,
                From = from,
                To = to,
                Age = 0f,
                Life = life,
                Spin = Random.insideUnitSphere * 180f
            });
        }

        private static GameObject CreateFigure(Transform parent, string name, Vector3 position, Color color, PrimitiveType type)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.position = position;
            go.transform.localScale = type == PrimitiveType.Cube
                ? new Vector3(1.4f, 2.2f, 1.4f)
                : new Vector3(0.9f, 1.1f, 0.9f);
            Tint(go.GetComponent<Renderer>(), color);
            return go;
        }

        private static void Tint(Renderer renderer, Color color)
        {
            var shader = Shader.Find("Universal Render Pipeline/Unlit")
                ?? Shader.Find("Universal Render Pipeline/Lit")
                ?? Shader.Find("Unlit/Color")
                ?? Shader.Find("Standard");
            renderer.material = new Material(shader);
            SetColor(renderer, color);
        }

        private static void SetColor(Renderer renderer, Color color)
        {
            if (renderer == null) return;
            if (renderer.material.HasProperty("_BaseColor")) renderer.material.SetColor("_BaseColor", color);
            renderer.material.color = color;
        }
    }
}
