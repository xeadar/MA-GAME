using System.Collections.Generic;
using MoonArrow.Engine.Combat;
using UnityEngine;

namespace MoonArrow.Runtime
{
    /// <summary>
    /// 骨原與鏡壁共用的簡單 3D 佔位：旅者與同一個敵人。Break 時敵人改色。
    /// 戰鬥時把舞台放到空曠處，避免石柱擋住模型。
    /// </summary>
    public sealed class CombatPlaceholderStage : MonoBehaviour
    {
        public static readonly Vector3 StageOrigin = new Vector3(0f, 0f, 220f);

        private GameObject _root;
        private Transform _traveler;
        private Transform _foe;
        private Renderer _foeRenderer;
        private readonly List<Renderer> _hiddenWorld = new List<Renderer>();
        private static readonly Color TravelerColor = new Color(0.55f, 0.72f, 0.86f);
        private static readonly Color FoeColor = new Color(0.62f, 0.28f, 0.24f);
        private static readonly Color BreakColor = new Color(0.92f, 0.78f, 0.28f);

        public Transform Traveler => _traveler;
        public Transform Foe => _foe;

        public Vector3 FocusPoint
        {
            get
            {
                Ensure();
                return StageOrigin + new Vector3(0f, 1.15f, 0f);
            }
        }

        public void Show(bool visible, CombatPhase phase)
        {
            Ensure();
            _root.SetActive(visible);
            if (visible) HideWorld();
            else RestoreWorld();
            if (!visible || _foeRenderer == null) return;
            _foeRenderer.material.color = phase == CombatPhase.Break ? BreakColor : FoeColor;
        }

        public void FrameCombatCamera(Camera cam)
        {
            if (cam == null) return;
            Ensure();
            var focus = FocusPoint;
            cam.enabled = true;
            cam.orthographic = false;
            cam.fieldOfView = 60f;
            cam.nearClipPlane = 0.1f;
            cam.transform.position = focus + new Vector3(0f, 2.4f, -12.5f);
            cam.transform.LookAt(focus + new Vector3(0f, -1.35f, 0f));
        }

        private void Ensure()
        {
            if (_root != null) return;
            _root = new GameObject("CombatPlaceholderStage");
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "CombatGround";
            ground.transform.SetParent(_root.transform, false);
            ground.transform.position = StageOrigin;
            ground.transform.localScale = new Vector3(1.6f, 1f, 1.6f);
            Tint(ground.GetComponent<Renderer>(), new Color(0.28f, 0.30f, 0.32f));

            _traveler = CreateFigure(_root.transform, "TravelerPlaceholder", StageOrigin + new Vector3(-1.35f, 1.1f, 0f), TravelerColor, PrimitiveType.Capsule).transform;
            var foe = CreateFigure(_root.transform, "FoePlaceholder", StageOrigin + new Vector3(1.35f, 1.15f, 0f), FoeColor, PrimitiveType.Cube);
            _foe = foe.transform;
            _foeRenderer = foe.GetComponent<Renderer>();
            _root.SetActive(false);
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
            if (renderer.material.HasProperty("_BaseColor")) renderer.material.SetColor("_BaseColor", color);
            renderer.material.color = color;
        }
    }
}
