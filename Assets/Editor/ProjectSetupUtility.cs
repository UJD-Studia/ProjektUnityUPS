using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace UcieczkaPrzedSesja.EditorTools
{
    /// <summary>
    /// Narzędzie jednorazowej i idempotentnej inicjalizacji ustawień projektu Unity 6.7 LTS (2D URP)
    /// oraz utworzenia sceny testowej Sandbox_Mechanics.unity.
    /// </summary>
    // Wyłącza automatyczne czyszczenie pól statycznych w Unity 6.7 LTS (usuwa ostrzeżenia UAL0010 / UAL0013).
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class ProjectSetupUtility
    {
        private const string TagManagerPath = "ProjectSettings/TagManager.asset";
        private const string SandboxScenePath = "Assets/Scenes/Sandbox_Mechanics.unity";
        private const string SandboxFloorTexturePath = "Assets/Art/Environment/SandboxFloor_64.png";
        private const string SpriteLitMaterialPath = "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Lit-Default.mat";

        private const int RefResolutionX = 640;
        private const int RefResolutionY = 360;
        private const int TargetPpu = 64;

        private static readonly (int index, string name)[] PhysicsLayers =
        {
            (6, "Player"),
            (7, "Obstacles"),
            (8, "Furniture_Pushable"),
            (9, "Lecturers"),
            (10, "CoffeePuddle"),
            (11, "Collectibles")
        };

        // Kolejność od spodu (najbliżej tła) do góry (najbliżej kamery).
        // Puddles muszą być POD Walls, aby rozlana kawa nigdy nie rysowała się na ścianach.
        private static readonly string[] RequiredSortingLayers =
        {
            "Ground",
            "Puddles",
            "Walls",
            "Walls_Decor",
            "Props",
            "Walls_Top",
            "Effects",
            "UI_World"
        };

        [MenuItem("Tools/Ucieczka Przed Sesja/Initialize Project Settings")]
        public static void InitializeProjectSettings()
        {
            ConfigureSerializationAndQuality();
            ConfigureTagsAndLayers();
            ConfigureRenderer2DYsorting();
            EnsureSandboxFloorTexture();
            CreateSandboxScene();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[ProjectSetupUtility] Inicjalizacja projektu i sceny Sandbox_Mechanics zakończona pomyślnie.");
        }

        private static void ConfigureSerializationAndQuality()
        {
            // Tekstowa serializacja ułatwia merge i przeglądy PR w Git.
            EditorSettings.serializationMode = SerializationMode.ForceText;

            // Wyłączamy wygładzanie krawędzi, aby nie rozmywać Pixel Artu.
            QualitySettings.antiAliasing = 0;
        }

        private static void ConfigureTagsAndLayers()
        {
            UnityEngine.Object[] assets = AssetDatabase.LoadAllAssetsAtPath(TagManagerPath);
            if (assets == null || assets.Length == 0)
            {
                Debug.LogError("[ProjectSetupUtility] Nie znaleziono pliku ProjectSettings/TagManager.asset.");
                return;
            }

            SerializedObject tagManager = new SerializedObject(assets[0]);

            // Rejestracja warstw fizyki (indeksy 6–11).
            SerializedProperty layersProp = tagManager.FindProperty("layers");
            if (layersProp != null)
            {
                foreach ((int index, string layerName) in PhysicsLayers)
                {
                    if (index < layersProp.arraySize)
                    {
                        layersProp.GetArrayElementAtIndex(index).stringValue = layerName;
                    }
                }
            }

            // Rejestracja Sorting Layers z zachowaniem warstwy Default (uniqueID = 0) na indeksie 0.
            SerializedProperty sortingLayersProp = tagManager.FindProperty("m_SortingLayers");
            if (sortingLayersProp != null)
            {
                Dictionary<string, uint> existingIds = new Dictionary<string, uint>();
                HashSet<uint> usedIds = new HashSet<uint> { 0u };

                for (int i = 0; i < sortingLayersProp.arraySize; i++)
                {
                    SerializedProperty element = sortingLayersProp.GetArrayElementAtIndex(i);
                    string existingName = element.FindPropertyRelative("name").stringValue;
                    uint existingId = (uint)element.FindPropertyRelative("uniqueID").intValue;

                    if (!string.IsNullOrEmpty(existingName) && !existingIds.ContainsKey(existingName))
                    {
                        existingIds[existingName] = existingId;
                        usedIds.Add(existingId);
                    }
                }

                uint nextId = 1001u;
                for (int i = 0; i < RequiredSortingLayers.Length; i++)
                {
                    string targetName = RequiredSortingLayers[i];
                    if (existingIds.ContainsKey(targetName))
                    {
                        continue;
                    }

                    while (usedIds.Contains(nextId))
                    {
                        nextId++;
                    }

                    int newIndex = sortingLayersProp.arraySize;
                    sortingLayersProp.InsertArrayElementAtIndex(newIndex);
                    SerializedProperty newElement = sortingLayersProp.GetArrayElementAtIndex(newIndex);
                    newElement.FindPropertyRelative("name").stringValue = targetName;
                    newElement.FindPropertyRelative("uniqueID").intValue = unchecked((int)nextId);
                    newElement.FindPropertyRelative("locked").boolValue = false;

                    usedIds.Add(nextId);
                    existingIds[targetName] = nextId;
                    nextId++;
                }
            }

            tagManager.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void ConfigureRenderer2DYsorting()
        {
            // Ustawienie osi sortowania Y również w globalnych GraphicsSettings.
            GraphicsSettings.transparencySortMode = TransparencySortMode.CustomAxis;
            GraphicsSettings.transparencySortAxis = new Vector3(0f, 1f, 0f);

            // Konfiguracja wszystkich assetów Renderer2DData w projekcie (URP 2D).
            string[] guids = AssetDatabase.FindAssets("t:Renderer2DData");
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                Renderer2DData rendererData = AssetDatabase.LoadAssetAtPath<Renderer2DData>(path);
                if (rendererData == null)
                {
                    continue;
                }

                SerializedObject serializedRenderer = new SerializedObject(rendererData);
                SerializedProperty modeProp = serializedRenderer.FindProperty("m_TransparencySortMode");
                SerializedProperty axisProp = serializedRenderer.FindProperty("m_TransparencySortAxis");

                if (modeProp != null)
                {
                    modeProp.intValue = (int)TransparencySortMode.CustomAxis;
                }

                if (axisProp != null)
                {
                    axisProp.vector3Value = new Vector3(0f, 1f, 0f);
                }

                serializedRenderer.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(rendererData);
            }
        }

        private static void EnsureSandboxFloorTexture()
        {
            if (File.Exists(SandboxFloorTexturePath))
            {
                return;
            }

            string directory = Path.GetDirectoryName(SandboxFloorTexturePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            // Generujemy prosty kafelek lastryko 64x64 px (styl korytarza UJD z subtelną fugą).
            Texture2D tex = new Texture2D(64, 64, TextureFormat.RGBA32, false);
            Color baseColor = new Color32(198, 194, 184, 255);
            Color borderColor = new Color32(138, 134, 124, 255);
            Color speckLight = new Color32(214, 210, 200, 255);
            Color speckDark = new Color32(174, 170, 160, 255);

            for (int y = 0; y < 64; y++)
            {
                for (int x = 0; x < 64; x++)
                {
                    bool isBorder = x == 0 || y == 0 || x == 63 || y == 63;
                    if (isBorder)
                    {
                        tex.SetPixel(x, y, borderColor);
                        continue;
                    }

                    int hash = (x * 73 + y * 151) % 37;
                    if (hash == 0)
                    {
                        tex.SetPixel(x, y, speckLight);
                    }
                    else if (hash == 11)
                    {
                        tex.SetPixel(x, y, speckDark);
                    }
                    else
                    {
                        tex.SetPixel(x, y, baseColor);
                    }
                }
            }

            tex.Apply();
            byte[] pngBytes = ImageConversion.EncodeToPNG(tex);
            Object.DestroyImmediate(tex);

            File.WriteAllBytes(SandboxFloorTexturePath, pngBytes);
            AssetDatabase.ImportAsset(SandboxFloorTexturePath, ImportAssetOptions.ForceUpdate);
        }

        private static void CreateSandboxScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // 1. Kamera główna z URP PixelPerfectCamera (640x360, PPU = 64).
            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            camObj.transform.position = new Vector3(0f, 0f, -10f);

            Camera cam = camObj.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = (RefResolutionY / 2f) / TargetPpu; // 2.8125
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.08f, 0.08f, 0.10f, 1f);
            cam.allowHDR = false;
            cam.allowMSAA = false;
            cam.allowDynamicResolution = false;

            camObj.AddComponent<AudioListener>();

            UniversalAdditionalCameraData camData = camObj.AddComponent<UniversalAdditionalCameraData>();
            camData.renderPostProcessing = false;
            camData.antialiasing = AntialiasingMode.None;

            PixelPerfectCamera ppCam = camObj.AddComponent<PixelPerfectCamera>();
            ppCam.assetsPPU = TargetPpu;
            ppCam.refResolutionX = RefResolutionX;
            ppCam.refResolutionY = RefResolutionY;
            ppCam.gridSnapping = PixelPerfectCamera.GridSnapping.PixelSnapping;
            ppCam.cropFrame = PixelPerfectCamera.CropFrame.Windowbox;

            // 2. Global Light 2D działające na wszystkie zarejestrowane Sorting Layers.
            GameObject lightObj = new GameObject("Global Light 2D");
            lightObj.transform.position = Vector3.zero;
            Light2D globalLight = lightObj.AddComponent<Light2D>();
            globalLight.lightType = Light2D.LightType.Global;
            globalLight.color = Color.white;
            globalLight.intensity = 1f;

            SerializedObject serializedLight = new SerializedObject(globalLight);
            SerializedProperty applyLayersProp = serializedLight.FindProperty("m_ApplyToSortingLayers");
            if (applyLayersProp != null)
            {
                SortingLayer[] allLayers = SortingLayer.layers;
                applyLayersProp.arraySize = allLayers.Length;
                for (int i = 0; i < allLayers.Length; i++)
                {
                    applyLayersProp.GetArrayElementAtIndex(i).intValue = allLayers[i].id;
                }
                serializedLight.ApplyModifiedPropertiesWithoutUndo();
            }

            // 3. Testowa podłoga z kafelka 64x64 i materiałem Sprite-Lit-Default.
            GameObject floorObj = new GameObject("Sandbox_Floor");
            floorObj.transform.position = new Vector3(0f, -5f, 0f); // Pivot = Bottom centruje 16x10 wokół (0, 0).

            SpriteRenderer floorRenderer = floorObj.AddComponent<SpriteRenderer>();
            Sprite floorSprite = AssetDatabase.LoadAssetAtPath<Sprite>(SandboxFloorTexturePath);
            Material litMaterial = AssetDatabase.LoadAssetAtPath<Material>(SpriteLitMaterialPath);

            floorRenderer.sprite = floorSprite;
            if (litMaterial != null)
            {
                floorRenderer.sharedMaterial = litMaterial;
            }
            floorRenderer.sortingLayerName = "Ground";
            floorRenderer.sortingOrder = 0;
            floorRenderer.spriteSortPoint = SpriteSortPoint.Pivot;
            floorRenderer.drawMode = SpriteDrawMode.Tiled;
            floorRenderer.size = new Vector2(16f, 10f);

            EditorSceneManager.SaveScene(scene, SandboxScenePath);
        }
    }
}
