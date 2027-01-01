using MoonArrow.Engine.Combat;
using UnityEngine;

namespace MoonArrow.Runtime
{
    /// <summary>
    /// 骨原戰鬥的簡單 3D 佔位：旅者與同一個敵人。Break 時敵人改色。
    /// </summary>
    public sealed class CombatPlaceholderStage : MonoBehaviour
    {
        private GameObject _root;
        private Renderer _foeRenderer;
        private static readonly Color TravelerColor = new Color(0.55f, 0.72f, 0.86f);
        private static readonly Color FoeColor = new Color(0.62f, 0.28f, 0.24f);
        private static readonly Color BreakColor = new Color(0.92f, 0.78f, 0.28f);

        public void Show(bool visible, CombatPhase phase)
        {
            Ensure();
            _root.SetActive(visible);
            if (!visible || _foeRenderer == null) return;
            _foeRenderer.material.color = phase == CombatPhase.Break ? BreakColor : FoeColor;
        }

        private void Ensure()
        {
            if (_root != null) return;
            _root = new GameObject("CombatPlaceholderStage");
            var origin = RiftW1Layout.Site1BonePlain;
            CreateFigure(_root.transform, "TravelerPlaceholder", origin + new Vector3(-1.6f, 1f, 0f), TravelerColor, PrimitiveType.Capsule);
            var foe = CreateFigure(_root.transform, "FoePlaceholder", origin + new Vector3(1.6f, 1f, 0.4f), FoeColor, PrimitiveType.Cube);
            _foeRenderer = foe.GetComponent<Renderer>();
            _root.SetActive(false);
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
            var renderer = go.GetComponent<Renderer>();
            var shader = Shader.Find("Universal Render Pipeline/Unlit")
                ?? Shader.Find("Universal Render Pipeline/Lit")
                ?? Shader.Find("Unlit/Color")
                ?? Shader.Find("Standard");
            renderer.material = new Material(shader);
            if (renderer.material.HasProperty("_BaseColor")) renderer.material.SetColor("_BaseColor", color);
            renderer.material.color = color;
            return go;
        }
    }
}
