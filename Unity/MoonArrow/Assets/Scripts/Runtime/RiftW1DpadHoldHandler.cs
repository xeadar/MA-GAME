using UnityEngine;
using UnityEngine.EventSystems;

namespace MoonArrow.Runtime
{
    /// <summary>
    /// D-pad 按住處理。獨立檔名，避免 iOS 播放器找不到巢狀 MonoBehaviour。
    /// </summary>
    public sealed class RiftW1DpadHoldHandler : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public Vector2 Direction;
        public System.Func<RiftW1PlayerController> GetPlayer;
        private bool _holding;

        public void OnPointerDown(PointerEventData eventData)
        {
            _holding = true;
            GetPlayer?.Invoke()?.SetDpadInput(Direction);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _holding = false;
            GetPlayer?.Invoke()?.SetDpadInput(Vector2.zero);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (!_holding) return;
            _holding = false;
            GetPlayer?.Invoke()?.SetDpadInput(Vector2.zero);
        }
    }
}
