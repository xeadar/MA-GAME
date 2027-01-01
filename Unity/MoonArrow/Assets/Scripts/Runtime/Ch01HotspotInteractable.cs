using UnityEngine;

namespace MoonArrow.Runtime
{
    /// <summary>
    /// 3D interactive landmark bound directly to a hotspot or action ID in ch001.json.
    /// </summary>
    public sealed class Ch01HotspotInteractable : MonoBehaviour
    {
        public string TargetId;
        public string DisplayLabel;
        public string RequiredSceneId;
        public bool IsAction;
        public float InteractRadius = 5.5f;
        public Transform BeaconVisual;

        private Vector3 _beaconBasePos;
        private Vector3 _beaconBaseScale = Vector3.one * 0.55f;
        private bool _hasBasePos;
        private bool _isHighlighted;

        private void Start()
        {
            if (BeaconVisual != null)
            {
                _beaconBasePos = BeaconVisual.localPosition;
                _beaconBaseScale = BeaconVisual.localScale;
                _hasBasePos = true;
            }
        }

        private void Update()
        {
            if (BeaconVisual == null || !_hasBasePos) return;
            var bob = Mathf.Sin(Time.time * 2.6f + transform.position.z) * 0.12f;
            BeaconVisual.localPosition = _beaconBasePos + new Vector3(0f, bob, 0f);
            BeaconVisual.Rotate(Vector3.up, (_isHighlighted ? 95f : 38f) * Time.deltaTime, Space.World);
            var targetScale = _isHighlighted ? 1.25f : 1.0f;
            BeaconVisual.localScale = Vector3.Lerp(BeaconVisual.localScale, _beaconBaseScale * targetScale, Time.deltaTime * 8f);
        }

        public void SetHighlighted(bool highlighted)
        {
            _isHighlighted = highlighted;
        }
    }
}
