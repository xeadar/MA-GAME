using UnityEngine;

namespace MoonArrow.Runtime
{
    /// <summary>
    /// Boots the W1 whitebox. Player-facing title stays 無名旅者. No prose narration.
    /// </summary>
    public sealed class RiftW1WhiteboxBootstrap : MonoBehaviour
    {
        public string PlayerTitle => RiftW1Layout.PlayerTitle;
    }
}
