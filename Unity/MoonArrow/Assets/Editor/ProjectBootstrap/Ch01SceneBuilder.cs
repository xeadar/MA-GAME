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
using UnityEngine.SceneManagement;

namespace MoonArrow.EditorBootstrap
{
    public static class Ch01SceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/Ch01_Greybox.unity";
        private const string MaterialFolder = "Assets/Materials/Greybox";
        private const string IosBuildOutputPath = "/tmp/moonarrow-ios-xcode";

        public static void BuildAndSaveScene()
        {
            ConfigureProjectSettings();
            var mats = EnsureMaterials();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Overcast Bone Plain atmosphere
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.55f, 0.60f, 0.68f);
            RenderSettings.ambientEquatorColor = new Color(0.36f, 0.39f, 0.44f);
            RenderSettings.ambientGroundColor = new Color(0.20f, 0.21f, 0.24f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.16f, 0.19f, 0.25f);
            RenderSettings.fogStartDistance = 26f;
            RenderSettings.fogEndDistance = 72f;

            // Main Directional Light
            var lightGo = new GameObject("Directional Light");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(0.90f, 0.93f, 0.98f);
            light.intensity = 1.35f;
            light.shadows = LightShadows.Soft;
            lightGo.transform.rotation = Quaternion.Euler(48f, -28f, 0f);

            // Subtle rim light near Mirror Wall so silver mirrors & crimson ripples glow dramatically
            var wallLightGo = new GameObject("MirrorWallFillLight");
            var wallLight = wallLightGo.AddComponent<Light>();
            wallLight.type = LightType.Point;
            wallLight.color = new Color(0.75f, 0.85f, 1f);
            wallLight.intensity = 16f;
            wallLight.range = 24f;
            wallLightGo.transform.position = new Vector3(0f, 5.5f, 29.5f);

            // Ground plane (Bone Plain to Mirror Wall)
            var ground = CreateBlock("BonePlainGround", new Vector3(0f, -0.5f, 16f), new Vector3(36f, 1f, 64f), mats.Ground);

            // Corridor side markers & Bone Plain landmarks
            var envRoot = new GameObject("Environment_Ch01");
            BuildBonePlainEnvironment(envRoot.transform, mats);
            BuildCliffCorridor(envRoot.transform, mats);
            BuildMirrorWall(envRoot.transform, mats);

            // Protagonist cube placeholder (無名旅者)
            var playerRoot = new GameObject("Protagonist_UnnamedTraveler");
            playerRoot.transform.position = new Vector3(0f, 0f, 0f);
            var body = CreateBlock("Body", new Vector3(0f, 0.72f, 0f), new Vector3(0.78f, 1.35f, 0.62f), mats.PlayerBody, playerRoot.transform);
            Object.DestroyImmediate(body.GetComponent<Collider>());
            var head = CreateBlock("SilverHairHead", new Vector3(0f, 1.66f, 0f), new Vector3(0.56f, 0.52f, 0.56f), mats.PlayerHair, playerRoot.transform);
            Object.DestroyImmediate(head.GetComponent<Collider>());
            var rightHand = CreateBlock("RightHandAccent", new Vector3(0.46f, 0.82f, 0.16f), new Vector3(0.18f, 0.44f, 0.18f), mats.MirrorSilver, playerRoot.transform);
            Object.DestroyImmediate(rightHand.GetComponent<Collider>());

            // Camera with smooth follow
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.13f, 0.16f, 0.22f);
            cam.fieldOfView = 54f;
            cam.nearClipPlane = 0.2f;
            cam.farClipPlane = 160f;
            camGo.transform.position = new Vector3(0f, 7.6f, -9.2f);
            camGo.transform.LookAt(new Vector3(0f, 1.5f, 4.8f));
            var follow = camGo.AddComponent<Ch01CameraFollow>();
            follow.Target = playerRoot.transform;

            // Bootstrap + HUD + EventSystem
            var sysGo = new GameObject("MoonArrowSystems");
            var bootstrap = sysGo.AddComponent<Ch01GreyboxBootstrap>();
            var hud = sysGo.AddComponent<Ch01HudController>();
            var playerCtrl = playerRoot.AddComponent<Ch01PlayerController>();
            playerCtrl.Bootstrap = bootstrap;
            playerCtrl.MainCamera = cam;
            hud.Bootstrap = bootstrap;
            hud.Player = playerCtrl;
            hud.MainCamera = cam;

            var esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<InputSystemUIInputModule>();

            // Interactive 3D Hotspots mapped directly to ch001.json
            var hotspotsRoot = new GameObject("Hotspots_Ch01");

            CreateHotspot(hotspotsRoot.transform, "Hotspot_Bones", "hotspot.ch001.bones", "碎裂骨片",
                "scene.ch001.bonePlain", false, new Vector3(-3.0f, 0f, 4.6f), mats.BonePillar, mats.Beacon, new Vector3(1.8f, 0.7f, 1.5f));

            CreateHotspot(hotspotsRoot.transform, "Hotspot_Hands", "hotspot.ch001.hands", "自己的雙手",
                "scene.ch001.bonePlain", false, new Vector3(3.0f, 0f, 4.6f), mats.PathMarker, mats.Beacon, new Vector3(1.1f, 0.9f, 1.1f));

            CreateHotspot(hotspotsRoot.transform, "Hotspot_MetalScraps", "hotspot.ch001.metalScraps", "發黑金屬殘片",
                "scene.ch001.bonePlain", false, new Vector3(-3.4f, 0f, 10.2f), mats.DarkMetal, mats.Beacon, new Vector3(1.6f, 0.65f, 1.4f));

            CreateHotspot(hotspotsRoot.transform, "Action_HideRibs", "action.ch001.hide", "躲進倒扣肋骨",
                "scene.ch001.bonePlain", true, new Vector3(3.4f, 0f, 10.5f), mats.BonePillar, mats.Beacon, new Vector3(2.4f, 1.8f, 2.2f));

            CreateHotspot(hotspotsRoot.transform, "Hotspot_Beast", "hotspot.ch001.beast", "高空巨影",
                "scene.ch001.bonePlain", false, new Vector3(0f, 0f, 15.2f), mats.CliffRock, mats.CrimsonBeacon, new Vector3(1.6f, 0.5f, 1.6f));

            CreateHotspot(hotspotsRoot.transform, "Hotspot_Cry", "hotspot.ch001.cry", "求救聲",
                "scene.ch001.cliff", false, new Vector3(0f, 0f, 22.8f), mats.CliffRock, mats.CrimsonBeacon, new Vector3(1.3f, 1.2f, 1.3f));

            CreateHotspot(hotspotsRoot.transform, "Hotspot_Mirrors", "hotspot.ch001.mirrors", "圓形鏡面",
                "scene.ch001.mirrorWall", false, new Vector3(-2.3f, 0f, 30.8f), mats.MirrorSilver, mats.Beacon, new Vector3(1.5f, 1.4f, 1.2f));

            CreateHotspot(hotspotsRoot.transform, "Action_TouchMirror", "action.ch001.touchMirror", "觸碰鏡面",
                "scene.ch001.mirrorWall", true, new Vector3(2.3f, 0f, 30.8f), mats.MirrorCrimson, mats.CrimsonBeacon, new Vector3(1.5f, 1.4f, 1.2f));

            // Save scene & set as BuildSettings startup scene
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[Ch01SceneBuilder] Saved {ScenePath} and set as startup scene.");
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
                options = BuildOptions.None
            };

            var report = BuildPipeline.BuildPlayer(options);
            Debug.Log($"[Ch01SceneBuilder] iOS build result: {report.summary.result}, errors: {report.summary.totalErrors}, output: {IosBuildOutputPath}");
            if (report.summary.result != BuildResult.Succeeded)
            {
                EditorApplication.Exit(1);
                return;
            }
            EditorApplication.Exit(0);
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

        private static void BuildBonePlainEnvironment(Transform parent, GreyboxMaterials mats)
        {
            // Path marker stones leading north from Bone Plain to Mirror Wall
            for (var z = 2.5f; z <= 29f; z += 3.6f)
            {
                CreateBlock($"PathStone_{z:0}", new Vector3(0f, 0.04f, z), new Vector3(1.6f, 0.08f, 1.1f), mats.PathMarker, parent, false);
            }

            // Scattered pale bone pillars on Bone Plain
            Vector3[] bonePos =
            {
                new Vector3(-6.2f, 1.6f, 2.5f),
                new Vector3(6.5f, 2.1f, 3.8f),
                new Vector3(-7.0f, 2.6f, 8.2f),
                new Vector3(6.8f, 1.8f, 9.0f),
                new Vector3(-6.4f, 2.2f, 14.0f),
                new Vector3(6.2f, 2.8f, 14.8f)
            };
            Vector3[] boneScale =
            {
                new Vector3(0.9f, 3.4f, 0.9f),
                new Vector3(1.1f, 4.4f, 1.0f),
                new Vector3(1.2f, 5.4f, 1.1f),
                new Vector3(0.8f, 3.8f, 0.9f),
                new Vector3(1.0f, 4.6f, 1.0f),
                new Vector3(1.2f, 5.8f, 1.1f)
            };
            for (var i = 0; i < bonePos.Length; i++)
            {
                var b = CreateBlock($"BonePillar_{i}", bonePos[i], boneScale[i], mats.BonePillar, parent, false);
                b.transform.rotation = Quaternion.Euler(i % 2 == 0 ? 9f : -11f, i * 24f, i % 2 == 0 ? -7f : 8f);
            }

            // Inverted Giant Ribcage Shelter arch near (3.4, 0, 10.5)
            for (var r = 0; r < 3; r++)
            {
                var zOff = 9.4f + r * 1.1f;
                var leftRib = CreateBlock($"RibL_{r}", new Vector3(2.2f, 1.5f, zOff), new Vector3(0.32f, 3.0f, 0.36f), mats.BonePillar, parent, false);
                leftRib.transform.rotation = Quaternion.Euler(0f, 0f, -26f);
                var rightRib = CreateBlock($"RibR_{r}", new Vector3(4.6f, 1.5f, zOff), new Vector3(0.32f, 3.0f, 0.36f), mats.BonePillar, parent, false);
                rightRib.transform.rotation = Quaternion.Euler(0f, 0f, 26f);
            }

            // High-altitude eagle-like beast greybox silhouette overhead at Z = 15
            var beast = new GameObject("HighAltitudeBeastSilhouette");
            beast.transform.SetParent(parent, false);
            beast.transform.position = new Vector3(0f, 10.5f, 15.2f);
            CreateBlock("BeastBody", Vector3.zero, new Vector3(1.2f, 0.45f, 3.2f), mats.DarkMetal, beast.transform, false);
            var wingL = CreateBlock("WingL", new Vector3(-3.2f, 0.25f, 0f), new Vector3(5.6f, 0.18f, 1.3f), mats.DarkMetal, beast.transform, false);
            wingL.transform.rotation = Quaternion.Euler(0f, 10f, 8f);
            var wingR = CreateBlock("WingR", new Vector3(3.2f, 0.25f, 0f), new Vector3(5.6f, 0.18f, 1.3f), mats.DarkMetal, beast.transform, false);
            wingR.transform.rotation = Quaternion.Euler(0f, -10f, -8f);
        }

        private static void BuildCliffCorridor(Transform parent, GreyboxMaterials mats)
        {
            for (var i = 0; i < 4; i++)
            {
                var z = 18.5f + i * 3.8f;
                var h = 7.5f + (i % 2) * 2.5f;
                CreateBlock($"CliffLeft_{i}", new Vector3(-8.8f, h * 0.5f, z), new Vector3(3.6f, h, 3.8f), mats.CliffRock, parent, false);
                CreateBlock($"CliffRight_{i}", new Vector3(8.8f, (h + 1f) * 0.5f, z), new Vector3(3.6f, h + 1f, 3.8f), mats.CliffRock, parent, false);
            }
        }

        private static void BuildMirrorWall(Transform parent, GreyboxMaterials mats)
        {
            var wallRoot = new GameObject("MirrorWall_Landmark");
            wallRoot.transform.SetParent(parent, false);

            // Towering jagged slate cliff wall
            CreateBlock("MirrorCliffMain", new Vector3(0f, 6.5f, 35.0f), new Vector3(22f, 13f, 2.6f), mats.CliffRock, wallRoot.transform, false);
            CreateBlock("MirrorCliffButtressL", new Vector3(-8.0f, 7.5f, 34.0f), new Vector3(4.5f, 15f, 3.0f), mats.CliffRock, wallRoot.transform, false);
            CreateBlock("MirrorCliffButtressR", new Vector3(8.0f, 7.5f, 34.0f), new Vector3(4.5f, 15f, 3.0f), mats.CliffRock, wallRoot.transform, false);

            // Reflective silver circular mirrors with subtle crimson ripples (per ch001.json)
            Vector3[] mirrorCenters =
            {
                new Vector3(0f, 4.4f, 33.65f),
                new Vector3(-3.8f, 3.2f, 33.65f),
                new Vector3(3.8f, 3.4f, 33.65f),
                new Vector3(-2.4f, 6.8f, 33.65f),
                new Vector3(2.6f, 6.5f, 33.65f),
                new Vector3(-5.6f, 5.4f, 33.65f),
                new Vector3(5.6f, 5.2f, 33.65f)
            };
            float[] mirrorRadii = { 2.8f, 2.0f, 2.1f, 1.7f, 1.8f, 1.4f, 1.5f };

            for (var i = 0; i < mirrorCenters.Length; i++)
            {
                var disc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                disc.name = $"SilverMirror_{i}";
                disc.transform.SetParent(wallRoot.transform, false);
                disc.transform.position = mirrorCenters[i];
                disc.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
                disc.transform.localScale = new Vector3(mirrorRadii[i], 0.14f, mirrorRadii[i]);
                disc.GetComponent<Renderer>().sharedMaterial = mats.MirrorSilver;
                Object.DestroyImmediate(disc.GetComponent<Collider>());

                var ripple = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                ripple.name = $"CrimsonRipple_{i}";
                ripple.transform.SetParent(wallRoot.transform, false);
                ripple.transform.position = mirrorCenters[i] + new Vector3(0f, 0f, -0.10f);
                ripple.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
                ripple.transform.localScale = new Vector3(mirrorRadii[i] * 0.48f, 0.08f, mirrorRadii[i] * 0.48f);
                ripple.GetComponent<Renderer>().sharedMaterial = mats.MirrorCrimson;
                Object.DestroyImmediate(ripple.GetComponent<Collider>());
            }
        }

        private static void CreateHotspot(
            Transform parent,
            string goName,
            string targetId,
            string label,
            string requiredSceneId,
            bool isAction,
            Vector3 position,
            Material baseMat,
            Material beaconMat,
            Vector3 baseScale)
        {
            var root = new GameObject(goName);
            root.transform.SetParent(parent, false);
            root.transform.position = position;

            var baseBlock = CreateBlock("Base", new Vector3(0f, baseScale.y * 0.5f, 0f), baseScale, baseMat, root.transform, false);
            baseBlock.transform.rotation = Quaternion.Euler(0f, 18f, 0f);

            var beacon = GameObject.CreatePrimitive(PrimitiveType.Cube);
            beacon.name = "Beacon";
            beacon.transform.SetParent(root.transform, false);
            beacon.transform.localPosition = new Vector3(0f, baseScale.y + 0.9f, 0f);
            beacon.transform.localScale = new Vector3(0.55f, 0.55f, 0.55f);
            beacon.transform.localRotation = Quaternion.Euler(45f, 45f, 0f);
            beacon.GetComponent<Renderer>().sharedMaterial = beaconMat;
            Object.DestroyImmediate(beacon.GetComponent<Collider>());

            // Generous sphere collider for effortless mobile touch raycasting
            var col = root.AddComponent<SphereCollider>();
            col.center = new Vector3(0f, 1.2f, 0f);
            col.radius = 2.0f;

            var interactable = root.AddComponent<Ch01HotspotInteractable>();
            interactable.TargetId = targetId;
            interactable.DisplayLabel = label;
            interactable.RequiredSceneId = requiredSceneId;
            interactable.IsAction = isAction;
            interactable.InteractRadius = 6.2f;
            interactable.BeaconVisual = beacon.transform;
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

        private sealed class GreyboxMaterials
        {
            public Material Ground;
            public Material BonePillar;
            public Material DarkMetal;
            public Material CliffRock;
            public Material PathMarker;
            public Material PlayerBody;
            public Material PlayerHair;
            public Material Beacon;
            public Material CrimsonBeacon;
            public Material MirrorSilver;
            public Material MirrorCrimson;
        }

        private static GreyboxMaterials EnsureMaterials()
        {
            Directory.CreateDirectory(MaterialFolder);
            return new GreyboxMaterials
            {
                Ground = CreateOrUpdateMat("Mat_BoneGround", new Color(0.45f, 0.44f, 0.42f), 0.05f, 0.25f),
                BonePillar = CreateOrUpdateMat("Mat_BonePillar", new Color(0.84f, 0.81f, 0.76f), 0.05f, 0.35f),
                DarkMetal = CreateOrUpdateMat("Mat_DarkMetal", new Color(0.22f, 0.25f, 0.29f), 0.72f, 0.55f),
                CliffRock = CreateOrUpdateMat("Mat_CliffRock", new Color(0.24f, 0.27f, 0.31f), 0.08f, 0.28f),
                PathMarker = CreateOrUpdateMat("Mat_PathMarker", new Color(0.60f, 0.63f, 0.66f), 0.10f, 0.35f),
                PlayerBody = CreateOrUpdateMat("Mat_PlayerBody", new Color(0.24f, 0.30f, 0.40f), 0.10f, 0.42f),
                PlayerHair = CreateOrUpdateMat("Mat_PlayerHair", new Color(0.88f, 0.91f, 0.95f), 0.15f, 0.60f),
                Beacon = CreateOrUpdateMat("Mat_HotspotBeacon", new Color(0.48f, 0.80f, 0.98f), 0.25f, 0.75f, new Color(0.25f, 0.55f, 0.85f)),
                CrimsonBeacon = CreateOrUpdateMat("Mat_CrimsonBeacon", new Color(0.88f, 0.28f, 0.34f), 0.25f, 0.75f, new Color(0.68f, 0.16f, 0.22f)),
                MirrorSilver = CreateOrUpdateMat("Mat_MirrorSilver", new Color(0.82f, 0.90f, 0.98f), 0.85f, 0.92f, new Color(0.24f, 0.32f, 0.42f)),
                MirrorCrimson = CreateOrUpdateMat("Mat_MirrorCrimson", new Color(0.68f, 0.18f, 0.24f), 0.35f, 0.80f, new Color(0.55f, 0.10f, 0.16f))
            };
        }

        private static Material CreateOrUpdateMat(string name, Color baseColor, float metallic, float smoothness, Color? emission = null)
        {
            var path = $"{MaterialFolder}/{name}.mat";
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
            {
                Debug.LogError("[Ch01SceneBuilder] Could not find Universal Render Pipeline/Lit shader!");
                shader = Shader.Find("Standard");
            }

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

            mat.SetColor("_BaseColor", baseColor);
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Smoothness", smoothness);
            if (emission.HasValue)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", emission.Value);
            }
            EditorUtility.SetDirty(mat);
            return mat;
        }
    }
}
