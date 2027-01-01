using UnityEngine;

namespace MoonArrow.Runtime
{
    /// <summary>
    /// Distant east placeholder. Default off. Toggle does not explain visibility.
    /// </summary>
    public sealed class RiftW1EastPlaceholder : MonoBehaviour
    {
        public GameObject VisualRoot;

        public bool IsVisible => VisualRoot != null && VisualRoot.activeSelf;

        private void Awake()
        {
            SetVisible(false);
        }

        public void SetVisible(bool visible)
        {
            if (VisualRoot != null)
            {
                VisualRoot.SetActive(visible);
            }
        }

        public void Toggle()
        {
            SetVisible(!IsVisible);
        }
    }
}
