using System.IO;
using Juego3D;
using TMPro;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Juego3D.EditorTools
{
    /// <summary>
    /// Rebuilds both scenarios from code so the level is reproducible and reviewable instead of
    /// hand-crafted in the Editor.
    /// Batch: Unity.exe -batchmode -quit -projectPath . -executeMethod Juego3D.EditorTools.SceneBuilder.BuildAll
    /// Menu:  "Juego 3D / Reconstruir escenarios".
    /// </summary>
    public static class SceneBuilder
    {
        public const int CoinsPerScenario = 5;
        public const int TotalCoins = CoinsPerScenario * 2;

        private const string ScenesFolder = "Assets/Scenes";
        private const string MaterialsFolder = "Assets/Materiales";
        private const string PrefabsFolder = "Assets/Prefabs";

        private const string Scenario1Path = ScenesFolder + "/Escenario1.unity";
        private const string Scenario2Path = ScenesFolder + "/Escenario2.unity";
        private const string CoinPrefabPath = PrefabsFolder + "/Moneda.prefab";

        private static Material floorMaterial;
        private static Material obstacleMaterial;
        private static Material playerMaterial;
        private static Material coinMaterial;
        private static Material portalMaterial;
        private static bool skyboxAvailable;

        [MenuItem("Juego 3D/Reconstruir escenarios")]
        public static void BuildAll()
        {
            if (TMP_Settings.defaultFontAsset == null)
            {
                throw new BuildFailedException(
                    "TextMeshPro Essential Resources are missing. Import them before building the scenarios.");
            }

            EnsureFolder(ScenesFolder);
            EnsureFolder(MaterialsFolder);
            EnsureFolder(PrefabsFolder);
            EnsureTag("Coleccionable");
            CreateMaterials();

            GameObject coinPrefab = BuildCoinPrefab();

            BuildFirstScenario(coinPrefab);
            BuildSecondScenario(coinPrefab);
            ConfigureBuildSettings();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"[SceneBuilder] Scenarios rebuilt: {Scenario1Path}, {Scenario2Path} ({TotalCoins} coins total).");
        }

        // ---------------------------------------------------------------- scenarios

        private static void BuildFirstScenario(GameObject coinPrefab)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SetupLighting();
            CreateDirectionalLight(new Vector3(50f, 60f, 0f));

            GameObject player = CreatePlayer(new Vector3(0f, 0.5f, 0f));
            CreateCamera(new Vector3(0f, 10f, -10f), player.transform);
            CreateGameManager();

            GameObject levelRoot = new GameObject("Nivel");
            var level = levelRoot.AddComponent<LevelController>();

            CreatePrimitive("Suelo", PrimitiveType.Plane, null, Vector3.zero, new Vector3(2f, 1f, 2f), Vector3.zero, floorMaterial);
            CreatePrimitive("Pasarela", PrimitiveType.Plane, null, new Vector3(0f, 0f, 12.5f), new Vector3(0.4f, 1f, 0.5f), Vector3.zero, floorMaterial);

            GameObject walls = new GameObject("Paredes");
            CreatePrimitive("Pared1O", PrimitiveType.Cube, walls.transform, new Vector3(-10f, 0f, 0f), new Vector3(0.5f, 2f, 20.5f), Vector3.zero, floorMaterial);
            CreatePrimitive("Pared2E", PrimitiveType.Cube, walls.transform, new Vector3(10f, 0f, 0f), new Vector3(0.5f, 2f, 20.5f), Vector3.zero, floorMaterial);
            CreatePrimitive("Pared3S", PrimitiveType.Cube, walls.transform, new Vector3(0f, 0f, -10f), new Vector3(20.5f, 2f, 0.5f), Vector3.zero, floorMaterial);
            CreatePrimitive("Pared4N_Izq", PrimitiveType.Cube, walls.transform, new Vector3(-6.5f, 0f, 10f), new Vector3(8.5f, 2f, 0.5f), Vector3.zero, floorMaterial);
            CreatePrimitive("Pared4N_Der", PrimitiveType.Cube, walls.transform, new Vector3(6.5f, 0f, 10f), new Vector3(8.5f, 2f, 0.5f), Vector3.zero, floorMaterial);

            GameObject obstacles = new GameObject("Obstaculos");
            BuildObstacles(obstacles.transform, 10f);

            // Gateway blocked until the first scenario is complete.
            GameObject barrier = CreatePrimitive("Acceso bloqueado", PrimitiveType.Cube, null, new Vector3(0f, 0f, 10f), new Vector3(4.5f, 2f, 0.5f), Vector3.zero, obstacleMaterial);
            level.SetAccessBarrier(barrier);

            CreatePortal(new Vector3(0f, 0f, 13.4f), "Escenario2");

            GameObject collectables = new GameObject("Coleccionables");
            Vector3[] firstCoins =
            {
                new Vector3(-6f, 0.3f, 6f),
                new Vector3(6f, 0.3f, 6f),
                new Vector3(0f, 0.3f, -4f),
                new Vector3(-7f, 0.3f, -7f),
                new Vector3(7f, 0.3f, -7f)
            };
            SpawnCoins(coinPrefab, collectables.transform, firstCoins);

            CreateHud();

            EditorSceneManager.SaveScene(scene, Scenario1Path);
        }

        private static void BuildSecondScenario(GameObject coinPrefab)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SetupLighting();
            CreateDirectionalLight(new Vector3(45f, -35f, 0f));

            GameObject player = CreatePlayer(new Vector3(0f, 0.5f, -9f));
            CreateCamera(new Vector3(0f, 10f, -10f), player.transform);
            CreateGameManager();

            GameObject levelRoot = new GameObject("Nivel");
            levelRoot.AddComponent<LevelController>();

            CreatePrimitive("Suelo", PrimitiveType.Plane, null, Vector3.zero, new Vector3(2.4f, 1f, 2.4f), Vector3.zero, floorMaterial);

            GameObject walls = new GameObject("Paredes");
            CreatePrimitive("Pared1O", PrimitiveType.Cube, walls.transform, new Vector3(-12f, 0f, 0f), new Vector3(0.5f, 2f, 24.5f), Vector3.zero, floorMaterial);
            CreatePrimitive("Pared2E", PrimitiveType.Cube, walls.transform, new Vector3(12f, 0f, 0f), new Vector3(0.5f, 2f, 24.5f), Vector3.zero, floorMaterial);
            CreatePrimitive("Pared3S", PrimitiveType.Cube, walls.transform, new Vector3(0f, 0f, -12f), new Vector3(24.5f, 2f, 0.5f), Vector3.zero, floorMaterial);
            CreatePrimitive("Pared4N", PrimitiveType.Cube, walls.transform, new Vector3(0f, 0f, 12f), new Vector3(24.5f, 2f, 0.5f), Vector3.zero, floorMaterial);

            GameObject obstacles = new GameObject("Obstaculos");
            BuildObstacles(obstacles.transform, 12f);

            GameObject collectables = new GameObject("Coleccionables");
            Vector3[] secondCoins =
            {
                new Vector3(-8f, 0.3f, 8f),
                new Vector3(8f, 0.3f, 8f),
                new Vector3(0f, 0.3f, 1f),
                new Vector3(-7f, 0.3f, -2f),
                new Vector3(7f, 0.3f, -2f)
            };
            SpawnCoins(coinPrefab, collectables.transform, secondCoins);

            CreateHud();

            EditorSceneManager.SaveScene(scene, Scenario2Path);
        }

        private static void BuildObstacles(Transform parent, float halfSize)
        {
            Vector3[] pillars =
            {
                new Vector3(-3.5f, 1f, 1f),
                new Vector3(3.5f, 1f, 1.5f),
                new Vector3(0f, 1f, -2f)
            };

            for (int i = 0; i < pillars.Length; i++)
            {
                CreatePrimitive($"Pilar_{i + 1}", PrimitiveType.Cylinder, parent, pillars[i], new Vector3(1.2f, 1f, 1.2f), Vector3.zero, obstacleMaterial);
            }

            float barrierZ = halfSize * 0.45f;
            CreatePrimitive("Barrera_1", PrimitiveType.Cube, parent, new Vector3(-4.5f, 0.75f, barrierZ), new Vector3(5f, 1.5f, 0.5f), Vector3.zero, obstacleMaterial);
            CreatePrimitive("Barrera_2", PrimitiveType.Cube, parent, new Vector3(4.5f, 0.75f, barrierZ), new Vector3(5f, 1.5f, 0.5f), Vector3.zero, obstacleMaterial);
        }

        private static void SpawnCoins(GameObject coinPrefab, Transform parent, Vector3[] positions)
        {
            foreach (Vector3 position in positions)
            {
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(coinPrefab);
                instance.transform.SetParent(parent, false);
                instance.transform.position = position;
            }
        }

        // ---------------------------------------------------------------- actors

        private static GameObject CreatePlayer(Vector3 position)
        {
            GameObject player = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            player.name = "Jugador";
            player.tag = "Player";
            player.transform.position = position;
            player.GetComponent<MeshRenderer>().sharedMaterial = playerMaterial;

            var body = player.AddComponent<Rigidbody>();
            body.mass = 1f;
            body.linearDamping = 0.2f;
            body.angularDamping = 0.05f;

            player.AddComponent<PlayerMovement>();
            return player;
        }

        private static void CreateCamera(Vector3 position, Transform target)
        {
            var go = new GameObject("Main Camera");
            go.tag = "MainCamera";

            var camera = go.AddComponent<Camera>();
            camera.clearFlags = skyboxAvailable ? CameraClearFlags.Skybox : CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.09f, 0.12f, 0.20f);
            camera.fieldOfView = 60f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 200f;

            go.AddComponent<UniversalAdditionalCameraData>();
            go.transform.position = position;
            go.transform.rotation = Quaternion.Euler(45f, 0f, 0f);

            var follow = go.AddComponent<CameraFollow>();
            follow.SetTarget(target);
        }

        private static void CreateGameManager()
        {
            var go = new GameObject("GameManager");
            var manager = go.AddComponent<GameManager>();

            var serialized = new SerializedObject(manager);
            serialized.FindProperty("totalCoins").intValue = TotalCoins;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void CreatePortal(Vector3 position, string nextScene)
        {
            var root = new GameObject("Portal");
            root.transform.position = position;

            var trigger = root.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, 1.6f, 0f);
            trigger.size = new Vector3(3.2f, 3.2f, 1.5f);

            var portal = root.AddComponent<Portal>();
            portal.SetNextScene(nextScene);

            CreatePrimitive("Marco_Izq", PrimitiveType.Cylinder, root.transform, new Vector3(-1.6f, 1.2f, 0f), new Vector3(0.3f, 1.2f, 0.3f), Vector3.zero, obstacleMaterial);
            CreatePrimitive("Marco_Der", PrimitiveType.Cylinder, root.transform, new Vector3(1.6f, 1.2f, 0f), new Vector3(0.3f, 1.2f, 0.3f), Vector3.zero, obstacleMaterial);
            CreatePrimitive("Disco", PrimitiveType.Cylinder, root.transform, new Vector3(0f, 1.6f, 0f), new Vector3(1.3f, 0.05f, 1.3f), new Vector3(90f, 0f, 0f), portalMaterial);
        }

        private static void CreateDirectionalLight(Vector3 eulerRotation)
        {
            var go = new GameObject("Directional Light");
            var light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.3f;
            light.color = new Color(1f, 0.96f, 0.88f);
            light.shadows = LightShadows.Soft;
            go.transform.rotation = Quaternion.Euler(eulerRotation);
        }

        // ---------------------------------------------------------------- hud

        private static void CreateHud()
        {
            var canvasGo = new GameObject("HUD", typeof(RectTransform));
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            Image coinsPanel = CreatePanel(canvasGo.transform, "Panel Monedas", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -24f), new Vector2(360f, 64f));
            TMP_Text coinsLabel = CreateText(coinsPanel.transform, "Texto Monedas", "Monedas: 0/10", TextAlignmentOptions.Left, 34f, Color.white);
            Stretch(coinsLabel.rectTransform, 16f, 0f);

            Image timePanel = CreatePanel(canvasGo.transform, "Panel Tiempo", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-24f, -24f), new Vector2(300f, 64f));
            TMP_Text timeLabel = CreateText(timePanel.transform, "Texto Tiempo", "Tiempo: 00:00", TextAlignmentOptions.Right, 34f, Color.white);
            Stretch(timeLabel.rectTransform, 16f, 0f);

            TMP_Text hintLabel = CreateText(canvasGo.transform, "Texto Portal bloqueado", string.Empty, TextAlignmentOptions.Center, 32f, new Color(1f, 0.85f, 0.25f));
            var hintRect = hintLabel.rectTransform;
            hintRect.anchorMin = new Vector2(0.5f, 0f);
            hintRect.anchorMax = new Vector2(0.5f, 0f);
            hintRect.pivot = new Vector2(0.5f, 0f);
            hintRect.anchoredPosition = new Vector2(0f, 60f);
            hintRect.sizeDelta = new Vector2(1100f, 60f);
            hintLabel.gameObject.SetActive(false);

            Image victoryPanel = CreatePanel(canvasGo.transform, "Panel Victoria", Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, new Color(0f, 0f, 0f, 0.78f));
            var victoryRect = (RectTransform)victoryPanel.transform;
            victoryRect.offsetMin = Vector2.zero;
            victoryRect.offsetMax = Vector2.zero;

            TMP_Text victoryLabel = CreateText(victoryPanel.transform, "Texto Victoria", "¡Ganaste! Monedas recolectadas: 0", TextAlignmentOptions.Center, 64f, Color.white);
            Stretch(victoryLabel.rectTransform, 80f, 140f);
            victoryLabel.fontStyle = FontStyles.Bold;

            var hud = canvasGo.AddComponent<HudController>();
            hud.Bind(coinsLabel, timeLabel, victoryPanel.gameObject, victoryLabel, hintLabel);
            victoryPanel.gameObject.SetActive(false);
        }

        private static Image CreatePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPosition, Vector2 size)
        {
            return CreatePanel(parent, name, anchorMin, anchorMax, pivot, anchoredPosition, size, new Color(0f, 0f, 0f, 0.45f));
        }

        private static Image CreatePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPosition, Vector2 size, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);

            var rect = (RectTransform)go.transform;
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;

            var image = go.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private static TMP_Text CreateText(Transform parent, string name, string content, TextAlignmentOptions alignment, float fontSize, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);

            var text = go.AddComponent<TextMeshProUGUI>();
            text.text = content;
            text.alignment = alignment;
            text.fontSize = fontSize;
            text.color = color;
            text.fontStyle = FontStyles.Bold;
            text.raycastTarget = false;
            text.font = TMP_Settings.defaultFontAsset;
            return text;
        }

        private static void Stretch(RectTransform rect, float horizontalPadding, float verticalPadding)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = new Vector2(horizontalPadding, verticalPadding);
            rect.offsetMax = new Vector2(-horizontalPadding, -verticalPadding);
        }

        // ---------------------------------------------------------------- assets

        private static void CreateMaterials()
        {
            floorMaterial = CreateMaterial("Fondo", new Color(0.20f, 0.23f, 0.30f), 0f, 0.15f);
            obstacleMaterial = CreateMaterial("Obstaculo", new Color(0.66f, 0.25f, 0.20f), 0.1f, 0.35f);
            playerMaterial = CreateMaterial("Jugador", new Color(0.22f, 0.48f, 0.85f), 0.2f, 0.6f);
            coinMaterial = CreateMaterial("Oro", new Color(1f, 0.78f, 0.20f), 0.5f, 0.5f);
            portalMaterial = CreateEmissiveMaterial("Portal", new Color(0.15f, 0.85f, 1f));
        }

        private static Material CreateMaterial(string name, Color color, float metallic, float smoothness)
        {
            string path = $"{MaterialsFolder}/{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);

            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(material, path);
            }

            material.SetColor("_BaseColor", color);
            material.SetFloat("_Metallic", metallic);
            material.SetFloat("_Smoothness", smoothness);
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Material CreateEmissiveMaterial(string name, Color color)
        {
            Material material = CreateMaterial(name, color, 0f, 0.8f);
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * 2f);
            material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static GameObject BuildCoinPrefab()
        {
            var root = new GameObject("Moneda");
            root.tag = "Coleccionable";

            var visual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            visual.name = "Visual";
            Object.DestroyImmediate(visual.GetComponent<Collider>());
            visual.transform.SetParent(root.transform, false);
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            visual.transform.localScale = new Vector3(0.8f, 0.06f, 0.8f);
            visual.GetComponent<MeshRenderer>().sharedMaterial = coinMaterial;

            var trigger = root.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = Vector3.zero;
            trigger.size = new Vector3(1.1f, 1.1f, 1.1f);

            var body = root.AddComponent<Rigidbody>();
            body.useGravity = false;
            body.isKinematic = true;

            root.AddComponent<Spinner>();
            root.AddComponent<Coin>();

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, CoinPrefabPath);
            Object.DestroyImmediate(root);
            return prefab;
        }

        // ---------------------------------------------------------------- helpers

        private static GameObject CreatePrimitive(string name, PrimitiveType type, Transform parent, Vector3 position, Vector3 scale, Vector3 eulerRotation, Material material)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localRotation = Quaternion.Euler(eulerRotation);
            go.transform.localScale = scale;

            if (material != null)
            {
                go.GetComponent<MeshRenderer>().sharedMaterial = material;
            }

            // Cylinders ship with a capsule collider, which rolls the player off pillars.
            // A convex mesh collider follows the actual pillar shape.
            if (type == PrimitiveType.Cylinder)
            {
                Mesh sharedMesh = go.GetComponent<MeshFilter>().sharedMesh;
                Object.DestroyImmediate(go.GetComponent<Collider>());

                var meshCollider = go.AddComponent<MeshCollider>();
                meshCollider.sharedMesh = sharedMesh;
                meshCollider.convex = true;
            }

            return go;
        }

        private static void SetupLighting()
        {
            RenderSettings.skybox = AssetDatabase.GetBuiltinExtraResource<Material>("Default-Skybox.mat");
            skyboxAvailable = RenderSettings.skybox != null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.42f, 0.45f, 0.52f);
            RenderSettings.fog = false;
        }

        private static void ConfigureBuildSettings()
        {
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(Scenario1Path, true),
                new EditorBuildSettingsScene(Scenario2Path, true)
            };
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            string parent = Path.GetDirectoryName(path)?.Replace('\\', '/');

            if (string.IsNullOrEmpty(parent) || !AssetDatabase.IsValidFolder(parent))
            {
                return;
            }

            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        private static void EnsureTag(string tag)
        {
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");

            if (assets == null || assets.Length == 0)
            {
                return;
            }

            var serialized = new SerializedObject(assets[0]);
            SerializedProperty tags = serialized.FindProperty("tags");

            for (int i = 0; i < tags.arraySize; i++)
            {
                if (tags.GetArrayElementAtIndex(i).stringValue == tag)
                {
                    return;
                }
            }

            tags.InsertArrayElementAtIndex(tags.arraySize);
            tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
