using System.IO;
using MoonArrow.Runtime;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;

namespace MoonArrow.EditorBootstrap
{
    public static class RiftW1SceneBuilder
    {
        private const string ScenePath = RiftW1Layout.ScenePath;
        private const string MaterialFolder = "Assets/Materials/Whitebox";
        private const string IosBuildOutputPath = "/tmp/moonarrow-rift-w1-ios";

        public static void BuildAndSaveScene()
        {
            ConfigureProjectSettings();
            var mats = EnsureMaterials();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.52f, 0.56f, 0.62f);
            RenderSettings.ambientEquatorColor = new Color(0.34f, 0.36f, 0.40f);
            RenderSettings.ambientGroundColor = new Color(0.18f, 0.19f, 0.21f);
            RenderSettings.fog = false;

            var lightGo = new GameObject("Directional Light");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(0.88f, 0.90f, 0.94f);
            light.intensity = 1.2f;
            light.shadows = LightShadows.Soft;
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            var world = new GameObject("Whitebox_RiftW1");
            BuildLowerTerrain(world.transform, mats);
            BuildLowerSites(world.transform, mats);
            BuildBrokenMirror(world.transform, mats);
            BuildUpperLayer(world.transform, mats);
            BuildBarrier(world.transform);
            BuildEastPlaceholder(world.transform, mats);
            PlaceMarkers(world.transform);

            var playerRoot = BuildPlayer(mats);
            var cam = BuildCamera(playerRoot.transform);
            BuildSystems(playerRoot, cam);

            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true),
                new EditorBuildSettingsScene("Assets/Scenes/Ch01_Greybox.unity", true)
            };

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[RiftW1SceneBuilder] Saved " + ScenePath);
        }

        public static void BuildIosSimulator()
        {
            BuildAndSaveScene();
            if (Directory.Exists(IosBuildOutputPath))
            {
                Directory.Delete(IosBuildOutputPath, true);
            }

            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = IosBuildOutputPath,
                target = BuildTarget.iOS,
                options = BuildOptions.Development
            };

            var report = BuildPipeline.BuildPlayer(options);
            Debug.Log($"[RiftW1SceneBuilder] iOS build {report.summary.result}, errors {report.summary.totalErrors}");
            EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
        }

        private static void ConfigureProjectSettings()
        {
            PlayerSettings.companyName = "MoonArrow";
            PlayerSettings.productName = "月矢";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, "com.magame.MoonArrow");
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.iOS.sdkVersion = iOSSdkVersion.SimulatorSDK;
            PlayerSettings.iOS.targetOSVersionString = "16.0";
            PlayerSettings.iOS.appleEnableAutomaticSigning = false;

            var rpAsset = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>("Assets/Settings/Mobile_RPAsset.asset");
            if (rpAsset != null)
            {
                GraphicsSettings.defaultRenderPipeline = rpAsset;
            }
        }

        private static void BuildLowerTerrain(Transform parent, Mats mats)
        {
            var root = new GameObject("LowerLayer");
            root.transform.SetParent(parent, false);

            CreateBlock("LowerGround", new Vector3(4f, -0.5f, 0f), new Vector3(190f, 1f, 220f), mats.Ground, root.transform);

            // Visual rift trench, still walkable as a shallow cut rather than a corridor.
            CreateBlock("RiftTrench", new Vector3(-6f, -0.72f, 4f), new Vector3(18f, 0.5f, 150f), mats.Rift, root.transform)
                .transform.rotation = Quaternion.Euler(0f, 18f, 0f);

            CreateBlock("WestTerrace", new Vector3(-62f, 1.4f, -6f), new Vector3(28f, 2.8f, 90f), mats.Terrace, root.transform);
            CreateBlock("EastTerrace", new Vector3(68f, 1.2f, 8f), new Vector3(26f, 2.4f, 86f), mats.Terrace, root.transform);
        }

        private static void BuildLowerSites(Transform parent, Mats mats)
        {
            var root = new GameObject("LowerSites");
            root.transform.SetParent(parent, false);

            var bone = new GameObject("SiteVolume_1");
            bone.transform.SetParent(root.transform, false);
            bone.transform.position = RiftW1Layout.Site1BonePlain;
            for (var i = 0; i < 8; i++)
            {
                var p = new Vector3((i % 4) * 4.2f - 6f, 1.6f + (i % 3) * 0.4f, (i / 4) * 5.5f - 3f);
                var pillar = CreateBlock($"BonePile_{i}", p, new Vector3(1.1f, 3.2f + (i % 3), 1.1f), mats.Bone, bone.transform, false);
                pillar.transform.localRotation = Quaternion.Euler(i * 7f, i * 18f, i % 2 == 0 ? 8f : -6f);
            }
            CreateBlock("LowGround", new Vector3(0f, 0.08f, 8f), new Vector3(16f, 0.16f, 10f), mats.Path, bone.transform, false);
            for (var r = 0; r < 3; r++)
            {
                var left = CreateBlock($"RibL_{r}", new Vector3(5.4f, 1.5f, -1.2f + r * 1.1f), new Vector3(0.32f, 3f, 0.36f), mats.Bone, bone.transform, false);
                left.transform.localRotation = Quaternion.Euler(0f, 0f, -26f);
                var right = CreateBlock($"RibR_{r}", new Vector3(7.8f, 1.5f, -1.2f + r * 1.1f), new Vector3(0.32f, 3f, 0.36f), mats.Bone, bone.transform, false);
                right.transform.localRotation = Quaternion.Euler(0f, 0f, 26f);
            }

            var mirror = new GameObject("SiteVolume_2");
            mirror.transform.SetParent(root.transform, false);
            mirror.transform.position = RiftW1Layout.Site2MirrorWall;
            CreateBlock("MirrorCliff", new Vector3(0f, 9f, 4f), new Vector3(22f, 18f, 3.2f), mats.Cliff, mirror.transform);
            for (var i = 0; i < 6; i++)
            {
                var disc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                disc.name = $"MirrorPlane_{i}";
                disc.transform.SetParent(mirror.transform, false);
                disc.transform.localPosition = new Vector3(-7f + (i % 3) * 6.5f, 3.2f + (i / 3) * 4.2f, 2.3f);
                disc.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                disc.transform.localScale = new Vector3(2.2f, 0.08f, 2.2f);
                disc.GetComponent<Renderer>().sharedMaterial = mats.Mirror;
                Object.DestroyImmediate(disc.GetComponent<Collider>());
            }

            var village = new GameObject("SiteVolume_3");
            village.transform.SetParent(root.transform, false);
            village.transform.position = RiftW1Layout.Site3Village;
            CreateBlock("Street", new Vector3(0f, 0.06f, 0f), new Vector3(10f, 0.12f, 28f), mats.Path, village.transform, false);
            CreateBlock("HouseW1", new Vector3(-8f, 1.6f, -8f), new Vector3(5f, 3.2f, 5f), mats.Stone, village.transform);
            CreateBlock("HouseE1", new Vector3(8f, 1.5f, -7f), new Vector3(4.6f, 3f, 4.6f), mats.Stone, village.transform);
            CreateBlock("HouseW2", new Vector3(-8.2f, 1.4f, 2f), new Vector3(4.8f, 2.8f, 4.4f), mats.Stone, village.transform);
            CreateBlock("HouseE2", new Vector3(8.4f, 1.7f, 3f), new Vector3(5.2f, 3.4f, 4.8f), mats.Stone, village.transform);
            CreateBlock("Plaza", new Vector3(0f, 0.08f, 10f), new Vector3(14f, 0.16f, 12f), mats.Path, village.transform, false);
            CreateBlock("Stele", new Vector3(0f, 1.6f, 10f), new Vector3(1.2f, 3.2f, 0.4f), mats.Cliff, village.transform);

            var tower = new GameObject("SiteVolume_4");
            tower.transform.SetParent(root.transform, false);
            tower.transform.position = RiftW1Layout.Site4Watchtower;
            CreateBlock("HighGround", new Vector3(0f, 1.2f, 0f), new Vector3(16f, 2.4f, 16f), mats.Terrace, tower.transform);
            CreateBlock("TowerShaft", new Vector3(0f, 10f, 0f), new Vector3(5.2f, 16f, 5.2f), mats.Stone, tower.transform);
            CreateBlock("TowerTop", new Vector3(0f, 18.6f, 0f), new Vector3(7.2f, 1.4f, 7.2f), mats.Cliff, tower.transform);

            CreatePathStrip(root.transform, mats.Path, RiftW1Layout.Spawn, RiftW1Layout.Site1BonePlain);
            CreatePathStrip(root.transform, mats.Path, RiftW1Layout.Site1BonePlain, RiftW1Layout.Site2MirrorWall);
            CreatePathStrip(root.transform, mats.Path, RiftW1Layout.Site2MirrorWall, RiftW1Layout.Site3Village);
            CreatePathStrip(root.transform, mats.Path, RiftW1Layout.Site3Village, RiftW1Layout.Site4Watchtower);
            CreatePathStrip(root.transform, mats.Path, RiftW1Layout.Site3Village + new Vector3(0f, 0f, 14f), RiftW1Layout.BrokenMirror);
        }

        private static void BuildBrokenMirror(Transform parent, Mats mats)
        {
            var root = new GameObject("BrokenMirrorCrossing");
            root.transform.SetParent(parent, false);
            root.transform.position = RiftW1Layout.BrokenMirror;

            CreateBlock("BlackCliff", new Vector3(0f, 16f, 6f), new Vector3(46f, 32f, 4f), mats.Cliff, root.transform);
            var crack = CreateBlock("MirrorCrack", new Vector3(0f, 3.4f, 3.7f), new Vector3(6.2f, 7.2f, 0.22f), mats.Mirror, root.transform, false);
            var shardL = CreateBlock("MirrorShardL", new Vector3(-4.4f, 2.6f, 3.5f), new Vector3(1.6f, 4.8f, 0.2f), mats.Mirror, root.transform, false);
            shardL.transform.localRotation = Quaternion.Euler(0f, 0f, 18f);
            var shardR = CreateBlock("MirrorShardR", new Vector3(4.6f, 2.1f, 3.5f), new Vector3(1.4f, 3.6f, 0.2f), mats.Mirror, root.transform, false);
            shardR.transform.localRotation = Quaternion.Euler(0f, 0f, -22f);

            var trigger = new GameObject("BrokenMirrorTrigger");
            trigger.transform.SetParent(root.transform, false);
            trigger.transform.localPosition = new Vector3(0f, 1.6f, 2.4f);
            var box = trigger.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(4.2f, 3.4f, 3.2f);

            var arrival = new GameObject("UpperArrival");
            arrival.transform.SetParent(parent, false);
            arrival.transform.position = RiftW1Layout.UpperArrival;

            var block = CreateBlock("ClosedReturn", new Vector3(0f, 1.6f, 3.2f), new Vector3(4.4f, 3.2f, 0.6f), mats.Cliff, root.transform);
            block.SetActive(false);

            var crossing = trigger.AddComponent<RiftW1BrokenMirror>();
            crossing.UpperArrival = arrival.transform;
            crossing.LowerReturnBlock = block;
        }

        private static void BuildUpperLayer(Transform parent, Mats mats)
        {
            var root = new GameObject("UpperLayer");
            root.transform.SetParent(parent, false);

            // Keep the upper cliff north of the broken-mirror crossing so the crack stays visible from the lower path.
            CreateBlock("UpperCliffFace", new Vector3(8f, 22f, 80f), new Vector3(52f, 44f, 6f), mats.Cliff, root.transform);
            CreateBlock("ArrivalLedge", RiftW1Layout.UpperArrival + new Vector3(0f, -0.6f, 0f), new Vector3(12f, 1.2f, 10f), mats.Upper, root.transform);

            for (var i = 0; i < 8; i++)
            {
                var t = i / 7f;
                var pos = Vector3.Lerp(RiftW1Layout.UpperArrival, RiftW1Layout.Site5Platform, t);
                pos.y -= 0.45f;
                CreateBlock($"ClimbStep_{i}", pos, new Vector3(6.5f, 0.9f, 4.2f), mats.Upper, root.transform);
            }

            var site5 = new GameObject("SiteVolume_5");
            site5.transform.SetParent(root.transform, false);
            site5.transform.position = RiftW1Layout.Site5Platform;
            CreateBlock("PlatformDeck", new Vector3(0f, -0.5f, 0f), new Vector3(28f, 1f, 22f), mats.Upper, site5.transform);
            for (var i = 0; i < 6; i++)
            {
                CreateBlock($"BrokenColumn_{i}", new Vector3(-10f + i * 4f, 1.6f, 8.5f), new Vector3(1.1f, 3.2f - (i % 3) * 0.6f, 1.1f), mats.Stone, site5.transform);
            }

            var pavilion = new GameObject("HalfCollapsedPavilion");
            pavilion.transform.SetParent(site5.transform, false);
            pavilion.transform.localPosition = new Vector3(-6f, 0f, -2f);
            CreateBlock("PavilionFloor", new Vector3(0f, 0.1f, 0f), new Vector3(8f, 0.2f, 7f), mats.Stone, pavilion.transform, false);
            CreateBlock("PavilionPostL", new Vector3(-3.2f, 1.8f, -2.6f), new Vector3(0.45f, 3.6f, 0.45f), mats.Stone, pavilion.transform);
            CreateBlock("PavilionPostR", new Vector3(3.2f, 1.8f, -2.6f), new Vector3(0.45f, 3.6f, 0.45f), mats.Stone, pavilion.transform);
            CreateBlock("PavilionPostBack", new Vector3(-3.2f, 1.8f, 2.6f), new Vector3(0.45f, 3.6f, 0.45f), mats.Stone, pavilion.transform);
            var roof = CreateBlock("PavilionRoofHalf", new Vector3(-1.4f, 3.7f, 0f), new Vector3(5.2f, 0.28f, 7.2f), mats.Cliff, pavilion.transform, false);
            roof.transform.localRotation = Quaternion.Euler(0f, 0f, 12f);

            CreatePathStrip(root.transform, mats.Path, RiftW1Layout.Site5Platform, RiftW1Layout.Site6Gate);

            var site6 = new GameObject("SiteVolume_6");
            site6.transform.SetParent(root.transform, false);
            site6.transform.position = RiftW1Layout.Site6Gate;
            CreateBlock("GateGround", new Vector3(0f, -0.5f, 4f), new Vector3(26f, 1f, 28f), mats.Upper, site6.transform);
            CreateBlock("SouthGateLeft", new Vector3(-6.5f, 7f, 0f), new Vector3(8f, 14f, 2.4f), mats.Cliff, site6.transform);
            CreateBlock("SouthGateRight", new Vector3(6.5f, 7f, 0f), new Vector3(8f, 14f, 2.4f), mats.Cliff, site6.transform);
            CreateBlock("SouthGateLintelBroken", new Vector3(0f, 12.4f, 0f), new Vector3(6f, 2.2f, 2.2f), mats.Stone, site6.transform);
            CreateBlock("InnerWallLeft", new Vector3(-8f, 6f, 14f), new Vector3(3f, 12f, 16f), mats.Cliff, site6.transform);
            CreateBlock("InnerWallRight", new Vector3(8f, 6f, 14f), new Vector3(3f, 12f, 16f), mats.Cliff, site6.transform);
            CreateBlock("InnerWallGapMarker", new Vector3(0f, 0.2f, 14f), new Vector3(6f, 0.2f, 3f), mats.Path, site6.transform, false);
        }

        private static void BuildBarrier(Transform parent)
        {
            var root = new GameObject("LowerLayerBarrier");
            root.transform.SetParent(parent, false);
            const int segments = 28;
            for (var i = 0; i < segments; i++)
            {
                var a0 = (i / (float)segments) * Mathf.PI * 2f;
                var a1 = ((i + 1) / (float)segments) * Mathf.PI * 2f;
                var p0 = EllipsePoint(a0);
                var p1 = EllipsePoint(a1);
                var mid = (p0 + p1) * 0.5f;
                var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
                wall.name = $"BarrierSegment_{i}";
                wall.transform.SetParent(root.transform, false);
                wall.transform.position = mid + Vector3.up * 4f;
                var delta = p1 - p0;
                wall.transform.rotation = Quaternion.LookRotation(new Vector3(-delta.z, 0f, delta.x).normalized, Vector3.up);
                wall.transform.localScale = new Vector3(0.8f, 8f, delta.magnitude + 0.6f);
                Object.DestroyImmediate(wall.GetComponent<Renderer>());
            }
        }

        private static Vector3 EllipsePoint(float angle)
        {
            return new Vector3(
                RiftW1Layout.BarrierCenterX + Mathf.Cos(angle) * RiftW1Layout.BarrierHalfWidth,
                0f,
                RiftW1Layout.BarrierCenterZ + Mathf.Sin(angle) * RiftW1Layout.BarrierHalfDepth);
        }

        private static void BuildEastPlaceholder(Transform parent, Mats mats)
        {
            var root = new GameObject("EastDistantPlaceholder");
            root.transform.SetParent(parent, false);
            var visual = new GameObject("VisualRoot");
            visual.transform.SetParent(root.transform, false);
            visual.transform.position = RiftW1Layout.EastPlaceholder;
            for (var i = 0; i < 7; i++)
            {
                var ang = i / 7f * Mathf.PI * 2f;
                CreateBlock($"Slab_{i}", new Vector3(Mathf.Cos(ang) * 10f, 10f, Mathf.Sin(ang) * 10f),
                    new Vector3(1.4f, 20f, 3.6f), mats.Mirror, visual.transform, false);
            }
            visual.SetActive(false);
            var toggle = root.AddComponent<RiftW1EastPlaceholder>();
            toggle.VisualRoot = visual;
        }

        private static void PlaceMarkers(Transform parent)
        {
            CreateMarker(parent, "Marker_Spawn", RiftW1Layout.Spawn);
            CreateMarker(parent, "Marker_1", RiftW1Layout.Site1BonePlain);
            CreateMarker(parent, "Marker_2", RiftW1Layout.Site2MirrorWall);
            CreateMarker(parent, "Marker_3", RiftW1Layout.Site3Village);
            CreateMarker(parent, "Marker_4", RiftW1Layout.Site4Watchtower);
            CreateMarker(parent, "Marker_BrokenMirror", RiftW1Layout.BrokenMirror);
            CreateMarker(parent, "Marker_5", RiftW1Layout.Site5Platform);
            CreateMarker(parent, "Marker_6", RiftW1Layout.Site6Gate);
        }

        private static void CreateMarker(Transform parent, string name, Vector3 pos)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
        }

        private static GameObject BuildPlayer(Mats mats)
        {
            var playerRoot = new GameObject("Protagonist_UnnamedTraveler");
            playerRoot.transform.position = RiftW1Layout.Spawn;
            var controller = playerRoot.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.35f;
            controller.center = new Vector3(0f, 0.9f, 0f);
            controller.stepOffset = 0.45f;
            controller.slopeLimit = 50f;

            var body = CreateBlock("Body", new Vector3(0f, 0.72f, 0f), new Vector3(0.78f, 1.35f, 0.62f), mats.PlayerBody, playerRoot.transform, false);
            var head = CreateBlock("Head", new Vector3(0f, 1.66f, 0f), new Vector3(0.56f, 0.52f, 0.56f), mats.PlayerHair, playerRoot.transform, false);
            playerRoot.AddComponent<RiftW1PlayerController>();
            return playerRoot;
        }

        private static Camera BuildCamera(Transform target)
        {
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.14f, 0.16f, 0.20f);
            cam.fieldOfView = 55f;
            cam.nearClipPlane = 0.2f;
            cam.farClipPlane = 420f;
            camGo.transform.position = target.position + new Vector3(0f, 7.6f, -11f);
            var rig = camGo.AddComponent<RiftW1CameraRig>();
            rig.Target = target;
            return cam;
        }

        private static void BuildSystems(GameObject playerRoot, Camera cam)
        {
            var sysGo = new GameObject("RiftW1Systems");
            sysGo.AddComponent<RiftW1WhiteboxBootstrap>();
            var hud = sysGo.AddComponent<RiftW1HudController>();
            var player = playerRoot.GetComponent<RiftW1PlayerController>();
            player.MainCamera = cam;
            player.CameraRig = cam.GetComponent<RiftW1CameraRig>();
            hud.Player = player;
            hud.EastPlaceholder = Object.FindFirstObjectByType<RiftW1EastPlaceholder>();

            var tour = sysGo.AddComponent<RiftW1CaptureTour>();
            tour.Player = player;
            tour.CameraRig = cam.GetComponent<RiftW1CameraRig>();
            tour.MainCamera = cam;

            var esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<InputSystemUIInputModule>();
        }

        private static void CreatePathStrip(Transform parent, Material mat, Vector3 from, Vector3 to)
        {
            var mid = (from + to) * 0.5f;
            mid.y = Mathf.Max(from.y, to.y) + 0.05f;
            var delta = to - from;
            delta.y = 0f;
            var strip = CreateBlock($"Path_{from.z:0}_{to.z:0}", mid, new Vector3(3.2f, 0.08f, Mathf.Max(4f, delta.magnitude)), mat, parent, false);
            if (delta.sqrMagnitude > 0.01f)
            {
                strip.transform.rotation = Quaternion.LookRotation(delta.normalized, Vector3.up);
            }
        }

        private static GameObject CreateBlock(
            string name,
            Vector3 pos,
            Vector3 scale,
            Material mat,
            Transform parent = null,
            bool keepCollider = true)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            if (!keepCollider)
            {
                Object.DestroyImmediate(go.GetComponent<Collider>());
            }
            return go;
        }

        private sealed class Mats
        {
            public Material Ground;
            public Material Rift;
            public Material Terrace;
            public Material Bone;
            public Material Cliff;
            public Material Path;
            public Material Stone;
            public Material Mirror;
            public Material Upper;
            public Material PlayerBody;
            public Material PlayerHair;
        }

        private static Mats EnsureMaterials()
        {
            Directory.CreateDirectory(MaterialFolder);
            return new Mats
            {
                Ground = Mat("Mat_W1_Ground", new Color(0.46f, 0.46f, 0.45f)),
                Rift = Mat("Mat_W1_Rift", new Color(0.28f, 0.29f, 0.32f)),
                Terrace = Mat("Mat_W1_Terrace", new Color(0.40f, 0.41f, 0.43f)),
                Bone = Mat("Mat_W1_Bone", new Color(0.78f, 0.76f, 0.72f)),
                Cliff = Mat("Mat_W1_Cliff", new Color(0.26f, 0.28f, 0.31f)),
                Path = Mat("Mat_W1_Path", new Color(0.58f, 0.59f, 0.60f)),
                Stone = Mat("Mat_W1_Stone", new Color(0.50f, 0.51f, 0.53f)),
                Mirror = Mat("Mat_W1_Mirror", new Color(0.74f, 0.80f, 0.86f)),
                Upper = Mat("Mat_W1_Upper", new Color(0.42f, 0.43f, 0.45f)),
                PlayerBody = Mat("Mat_W1_Player", new Color(0.24f, 0.30f, 0.40f)),
                PlayerHair = Mat("Mat_W1_Hair", new Color(0.86f, 0.89f, 0.93f))
            };
        }

        private static Material Mat(string name, Color color)
        {
            var path = $"{MaterialFolder}/{name}.mat";
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            else
            {
                mat.shader = shader;
            }
            mat.SetColor("_BaseColor", color);
            mat.SetFloat("_Metallic", 0.05f);
            mat.SetFloat("_Smoothness", 0.28f);
            EditorUtility.SetDirty(mat);
            return mat;
        }
    }
}
