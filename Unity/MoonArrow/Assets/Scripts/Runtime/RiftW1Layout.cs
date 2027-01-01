using UnityEngine;

namespace MoonArrow.Runtime
{
    /// <summary>
    /// W1 whitebox placement used by the scene builder and EditMode checks.
    /// These numbers are walkable layout only. They are not canon sizes.
    /// +Z is north, +X is east.
    /// </summary>
    public static class RiftW1Layout
    {
        public const string ScenePath = "Assets/Scenes/World_Rift_W1.unity";
        public const string PlayerTitle = "無名旅者";

        public static readonly Vector3 Spawn = new Vector3(2f, 1.1f, -78f);
        public static readonly Vector3 Site1BonePlain = new Vector3(0f, 0f, -52f);
        public static readonly Vector3 Site2MirrorWall = new Vector3(-38f, 0f, -8f);
        public static readonly Vector3 Site3Village = new Vector3(8f, 0f, 36f);
        public static readonly Vector3 Site4Watchtower = new Vector3(46f, 0f, 26f);
        public static readonly Vector3 BrokenMirror = new Vector3(10f, 0f, 68f);
        public static readonly Vector3 UpperArrival = new Vector3(10f, 29.2f, 76f);
        public static readonly Vector3 Site5Platform = new Vector3(4f, 46.2f, 96f);
        public static readonly Vector3 Site6Gate = new Vector3(-6f, 48.2f, 138f);
        public static readonly Vector3 EastPlaceholder = new Vector3(168f, 8f, 10f);
        public static readonly Vector3 BarrierProbeSouth = new Vector3(2f, 1.1f, -90f);

        public const float LowerLayerMaxY = 12f;
        public const float BarrierHalfWidth = 78f;
        public const float BarrierHalfDepth = 92f;
        public const float BarrierCenterX = 4f;
        public const float BarrierCenterZ = 0f;

        public static bool IsInsideLowerBarrier(Vector3 position)
        {
            var nx = (position.x - BarrierCenterX) / BarrierHalfWidth;
            var nz = (position.z - BarrierCenterZ) / BarrierHalfDepth;
            return (nx * nx) + (nz * nz) <= 1f;
        }
    }
}
