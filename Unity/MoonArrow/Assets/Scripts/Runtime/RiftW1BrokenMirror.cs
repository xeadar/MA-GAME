using UnityEngine;

namespace MoonArrow.Runtime
{
    /// <summary>
    /// One-way crossing: entering the broken mirror places the traveler on the upper layer.
    /// The crossing does not explain how the mirror works.
    /// </summary>
    public sealed class RiftW1BrokenMirror : MonoBehaviour
    {
        public Transform UpperArrival;
        public GameObject LowerReturnBlock;

        private bool _closed;

        private void OnTriggerEnter(Collider other)
        {
            TryCross(other);
        }

        private void OnTriggerStay(Collider other)
        {
            TryCross(other);
        }

        private void TryCross(Collider other)
        {
            if (_closed) return;
            var player = other.GetComponentInParent<RiftW1PlayerController>();
            if (player == null || UpperArrival == null) return;
            player.Teleport(UpperArrival.position);
            player.MarkCrossedBrokenMirror();
            _closed = true;
            if (LowerReturnBlock != null)
            {
                LowerReturnBlock.SetActive(true);
            }
        }
    }
}
