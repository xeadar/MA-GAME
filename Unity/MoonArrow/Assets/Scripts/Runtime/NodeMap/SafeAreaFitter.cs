using UnityEngine;

namespace MoonArrow.Runtime
{
    /// <summary>
    /// 把 UI 收進 Screen.safeArea，避開動態島與底部手勢區。
    /// 每幀重套，避免後續 Stretch 把錨點蓋回全螢幕。
    /// </summary>
    public sealed class SafeAreaFitter : MonoBehaviour
    {
        private RectTransform _rect;

        private void Awake()
        {
            _rect = GetComponent<RectTransform>();
            Apply();
        }

        private void OnEnable()
        {
            Apply();
        }

        private void LateUpdate()
        {
            Apply();
        }

        private void Apply()
        {
            if (_rect == null) _rect = GetComponent<RectTransform>();
            if (_rect == null || Screen.width <= 0 || Screen.height <= 0) return;

            var safe = Screen.safeArea;
            var min = safe.position;
            var max = min + safe.size;
            min.x /= Screen.width;
            min.y /= Screen.height;
            max.x /= Screen.width;
            max.y /= Screen.height;
            _rect.anchorMin = min;
            _rect.anchorMax = max;
            _rect.offsetMin = Vector2.zero;
            _rect.offsetMax = Vector2.zero;
        }
    }
}
