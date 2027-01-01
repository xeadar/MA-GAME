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
            Debug.Log("[RiftW1] Capture tour start. Renderers=" + FindObjectsByType<Renderer>(FindObjectsInactive.Exclude).Length
                + " player=" + (Player != null ? Player.transform.position.ToString() : "null"));

            yield return new WaitForSeconds(0.6f);
            yield return CaptureOverhead(Path.Combine(folder, "01-overhead.png"));
            yield return CaptureAt(RiftW1Layout.Spawn, RiftW1Layout.Site1BonePlain,
                Path.Combine(folder, "02-spawn-bone-plain.png"));
            var mirrorStand = RiftW1Layout.BrokenMirror + Vector3.up * 1.1f + Vector3.back * 9f;
            if (CameraRig != null) CameraRig.SetPitch(10f);
            yield return CaptureAt(mirrorStand, RiftW1Layout.BrokenMirror + Vector3.up * 3.4f,
                Path.Combine(folder, "03-broken-mirror.png"));
            if (CameraRig != null) CameraRig.SetPitch(22f);
            Player.Teleport(RiftW1Layout.UpperArrival);
            Player.MarkCrossedBrokenMirror();
            yield return CaptureAt(RiftW1Layout.Site5Platform, RiftW1Layout.Site5Platform + new Vector3(-6f, 0f, -2f),
                Path.Combine(folder, "04-upper-platform-5.png"));
            Player.Teleport(RiftW1Layout.BarrierProbeSouth);
            yield return CaptureAt(RiftW1Layout.BarrierProbeSouth, RiftW1Layout.BarrierProbeSouth + Vector3.forward * 16f,
                Path.Combine(folder, "05-barrier-boundary.png"));

            File.WriteAllText(Path.Combine(folder, "done.txt"), "ok");
            Debug.Log("[RiftW1] Capture tour wrote shots to " + folder);
        }

        private IEnumerator CaptureOverhead(string path)
        {
            if (CameraRig != null) CameraRig.SetOverhead(true);
            yield return CaptureFrame(path);
            if (CameraRig != null) CameraRig.SetOverhead(false);
        }

        private IEnumerator CaptureAt(Vector3 position, Vector3 lookTarget, string path)
        {
            if (CameraRig != null) CameraRig.SetOverhead(false);
            Player.Teleport(position);
            Player.Face(lookTarget);
            if (CameraRig != null) CameraRig.SnapBehindTarget();
            yield return CaptureFrame(path);
        }

        private static IEnumerator CaptureFrame(string path)
        {
            yield return null;
            yield return null;
            yield return new WaitForEndOfFrame();
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            if (tex != null)
            {
                File.WriteAllBytes(path, tex.EncodeToPNG());
                Object.Destroy(tex);
            }
            else
            {
                ScreenCapture.CaptureScreenshot(path);
                yield return new WaitForSeconds(0.5f);
            }
        }
    }
}
