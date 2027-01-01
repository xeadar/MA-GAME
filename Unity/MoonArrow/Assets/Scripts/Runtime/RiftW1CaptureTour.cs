using System.Collections;
using System.IO;
using UnityEngine;

namespace MoonArrow.Runtime
{
    /// <summary>
    /// Screenshot tour used only when the process is launched with -riftW1Capture.
    /// </summary>
    public sealed class RiftW1CaptureTour : MonoBehaviour
    {
        public RiftW1PlayerController Player;
        public RiftW1CameraRig CameraRig;
        public Camera MainCamera;

        private void Start()
        {
            if (!ShouldCapture()) return;
            StartCoroutine(RunTour());
        }

        private static bool ShouldCapture()
        {
            var args = System.Environment.GetCommandLineArgs();
            foreach (var arg in args)
            {
                if (arg == "-riftW1Capture") return true;
            }

            var flag = Path.Combine(Application.streamingAssetsPath, "riftw1-capture.flag");
            return File.Exists(flag);
        }

        private IEnumerator RunTour()
        {
            if (Player == null) Player = FindFirstObjectByType<RiftW1PlayerController>();
            if (CameraRig == null) CameraRig = FindFirstObjectByType<RiftW1CameraRig>();
            if (MainCamera == null) MainCamera = Camera.main;

            var folder = Path.Combine(Application.persistentDataPath, "rift-w1-shots");
            Directory.CreateDirectory(folder);

            yield return CaptureOverhead(Path.Combine(folder, "01-overhead.png"));
            yield return CaptureAt(RiftW1Layout.Spawn, Path.Combine(folder, "02-spawn-bone-plain.png"), false);
            yield return CaptureAt(RiftW1Layout.BrokenMirror + Vector3.up * 1.1f + Vector3.back * 4f,
                Path.Combine(folder, "03-broken-mirror.png"), false);
            Player.Teleport(RiftW1Layout.UpperArrival);
            Player.MarkCrossedBrokenMirror();
            yield return CaptureAt(RiftW1Layout.Site5Platform, Path.Combine(folder, "04-upper-platform-5.png"), false);
            Player.Teleport(RiftW1Layout.BarrierProbeSouth);
            yield return CaptureAt(RiftW1Layout.BarrierProbeSouth, Path.Combine(folder, "05-barrier-boundary.png"), false);

            File.WriteAllText(Path.Combine(folder, "done.txt"), "ok");
            Debug.Log("[RiftW1] Capture tour wrote shots to " + folder);
        }

        private IEnumerator CaptureOverhead(string path)
        {
            if (CameraRig != null) CameraRig.SetOverhead(true);
            yield return null;
            yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(path);
            yield return new WaitForSeconds(0.35f);
            if (CameraRig != null) CameraRig.SetOverhead(false);
        }

        private IEnumerator CaptureAt(Vector3 position, string path, bool overhead)
        {
            if (CameraRig != null) CameraRig.SetOverhead(overhead);
            Player.Teleport(position);
            if (CameraRig != null) CameraRig.SnapBehindTarget();
            yield return null;
            yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(path);
            yield return new WaitForSeconds(0.35f);
        }
    }
}
