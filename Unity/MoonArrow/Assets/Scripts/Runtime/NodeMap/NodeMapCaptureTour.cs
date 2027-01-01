using System.Collections;
using System.IO;
using UnityEngine;

namespace MoonArrow.Runtime
{
    /// <summary>
    /// 模擬器截圖用。在 persistentDataPath 放入 capture.flag 後啟動，依序切到四個畫面並存 PNG。
    /// </summary>
    public sealed class NodeMapCaptureTour : MonoBehaviour
    {
        private NodeMapPrototypeBootstrap _boot;

        public void Bind(NodeMapPrototypeBootstrap boot)
        {
            _boot = boot;
        }

        private void Start()
        {
            var flag = Path.Combine(Application.persistentDataPath, "capture.flag");
            if (File.Exists(flag))
            {
                StartCoroutine(Run());
            }
        }

        private IEnumerator Run()
        {
            var hud = GetComponent<NodeMapHudController>();
            yield return new WaitForSeconds(1.2f);

            _boot.Session.ForceShowCgFrame();
            hud?.Refresh();
            yield return Capture("02-cg-frame.png");

            _boot.Session.ForceShowNodeMap();
            hud?.Refresh();
            yield return Capture("01-node-map.png");

            _boot.Session.ForceShowCombat();
            hud?.Refresh();
            yield return Capture("03-combat.png");

            _boot.Session.ForceShowBreak();
            hud?.Refresh();
            yield return Capture("04-break.png");

            File.WriteAllText(Path.Combine(Application.persistentDataPath, "capture.done"), "ok");
        }

        private static IEnumerator Capture(string fileName)
        {
            yield return null;
            yield return null;
            yield return new WaitForEndOfFrame();
            yield return new WaitForEndOfFrame();
            var path = Path.Combine(Application.persistentDataPath, fileName);
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            if (tex != null)
            {
                File.WriteAllBytes(path, tex.EncodeToPNG());
                Object.Destroy(tex);
            }
            else
            {
                ScreenCapture.CaptureScreenshot(fileName);
                yield return new WaitForSeconds(0.6f);
            }
        }
    }
}
