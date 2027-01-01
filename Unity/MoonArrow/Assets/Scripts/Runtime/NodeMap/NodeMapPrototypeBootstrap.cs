using MoonArrow.Engine.Narrative;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MoonArrow.Runtime
{
    /// <summary>
    /// 在 W1 白盒場景上啟動節點地圖樣本。拿掉自由行走與 D-pad。
    /// </summary>
    public sealed class NodeMapPrototypeBootstrap : MonoBehaviour
    {
        public PrototypeSession Session { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoBoot()
        {
            var scene = SceneManager.GetActiveScene();
            if (scene.name != "World_Rift_W1") return;
            if (FindFirstObjectByType<NodeMapPrototypeBootstrap>() != null) return;
            var go = new GameObject("NodeMapPrototype");
            go.AddComponent<NodeMapPrototypeBootstrap>();
        }

        private void Awake()
        {
            Session = new PrototypeSession();
            DisableFreeWalk();
            gameObject.AddComponent<CombatPlaceholderStage>();
            gameObject.AddComponent<CombatDirector>().Bind(this);
            gameObject.AddComponent<NodeMapHudController>().Bind(this);
            gameObject.AddComponent<NodeMapCaptureTour>().Bind(this);
        }

        private static void DisableFreeWalk()
        {
            Debug.developerConsoleVisible = false;

            foreach (var hud in FindObjectsByType<RiftW1HudController>(FindObjectsSortMode.None))
            {
                hud.enabled = false;
                var canvas = hud.transform.Find("RiftW1HudCanvas");
                if (canvas != null) canvas.gameObject.SetActive(false);
            }

            foreach (var player in FindObjectsByType<RiftW1PlayerController>(FindObjectsSortMode.None))
            {
                player.enabled = false;
                foreach (var renderer in player.GetComponentsInChildren<Renderer>())
                {
                    renderer.enabled = false;
                }
            }

            foreach (var cam in FindObjectsByType<Camera>(FindObjectsSortMode.None))
            {
                cam.enabled = true;
                cam.gameObject.SetActive(true);
            }
        }
    }
}
