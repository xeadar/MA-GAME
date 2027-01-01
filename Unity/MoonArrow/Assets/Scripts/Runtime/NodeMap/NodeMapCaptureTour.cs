using System.Collections;
using System.IO;
using MoonArrow.Engine.Nodes;
using UnityEngine;

namespace MoonArrow.Runtime
{
    /// <summary>
    /// 模擬器截圖用。在 persistentDataPath 放入 capture.flag 後啟動，依序切到各步驟並存 PNG。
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

            var bone = MoonArrow.Engine.Narrative.NodeSequenceCatalog.Bone;
            for (var i = 0; i < bone.Steps.Count; i++)
            {
                _boot.Session.ForceShowNodeStep(RiftNodeIds.Bone, i);
                if (_boot.Session.Screen == MoonArrow.Engine.Narrative.PrototypeScreen.Combat)
                {
                    _boot.Session.CombatBasicAttack();
                    _boot.Session.CombatBasicAttack();
                    _boot.Session.CombatBasicAttack();
                }

                hud?.Refresh();
                var step = bone.Steps[i];
                var name = "n1-" + (i + 1).ToString("00") + "-" + step.Kind.ToString().ToLowerInvariant() + ".png";
                yield return Capture(name);
            }

            _boot.Session.ForceShowNodeTwo();
            hud?.Refresh();
            yield return Capture("n2-01-cg.png");

            _boot.Session.ForceShowNodeStep(RiftNodeIds.Mirror, 1);
            hud?.Refresh();
            yield return Capture("n2-02-dialogue.png");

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
