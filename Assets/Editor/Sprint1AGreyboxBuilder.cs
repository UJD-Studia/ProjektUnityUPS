using System.IO;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UcieczkaPrzedSesja.Data;
using UcieczkaPrzedSesja.Mechanics;
using UcieczkaPrzedSesja.Player;
using UcieczkaPrzedSesja.UI;

namespace UcieczkaPrzedSesja.EditorTools
{
    /// <summary>
    /// Jednorazowy generator zasobów Greybox dla Sprintu 1A:
    /// placeholdery 64x64, DefaultCoffeeConfig.asset, 6 prefabów i układ Sandbox_Mechanics.unity.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class Sprint1AGreyboxBuilder
    {
        private const string ConfigPath = "Assets/Scripts/Data/DefaultCoffeeConfig.asset";
        private const string InputActionsPath = "Assets/Settings/PlayerInputActions.inputactions";
        private const string ScenePath = "Assets/Scenes/Sandbox_Mechanics.unity";
        private const string SpriteLitMatPath = "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Lit-Default.mat";

        private const string StudentSpritePath = "Assets/Art/Characters/Student_Placeholder_64.png";
        private const string CupSpritePath = "Assets/Art/Props/CoffeeCup_Placeholder_64.png";
        private const string PuddleSpritePath = "Assets/Art/Props/CoffeePuddle_Placeholder_64.png";
        private const string VendingSpritePath = "Assets/Art/Props/VendingMachine_Placeholder_64.png";
        private const string DeskSpritePath = "Assets/Art/Props/Desk_Placeholder_64.png";
        private const string WallSpritePath = "Assets/Art/Environment/Wall_Placeholder_64.png";
        private const string ArrowSpritePath = "Assets/Art/UI/AimArrow_Placeholder_64.png";

        [MenuItem("Ucieczka przed Sesja/Build Sprint 1A Greybox")]
        public static string BuildAll()
        {
            GeneratePlaceholderSprites();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            CoffeeGameplayConfig config = CreateOrLoadConfig();
            InputActionAsset inputActions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputActionsPath);
            Material spriteLitMat = AssetDatabase.LoadAssetAtPath<Material>(SpriteLitMatPath);

            GameObject puddlePrefab = BuildCoffeePuddlePrefab(spriteLitMat);
            GameObject projectilePrefab = BuildCoffeeProjectilePrefab(spriteLitMat);
            GameObject pickupPrefab = BuildCoffeePickupPrefab(spriteLitMat);
            GameObject vendingPrefab = BuildVendingMachinePrefab(config, spriteLitMat);
            GameObject deskPrefab = BuildPushableDeskPrefab(config, spriteLitMat);
            GameObject studentPrefab = BuildStudentPrefab(config, inputActions, projectilePrefab, puddlePrefab, spriteLitMat);

            BuildSandboxScene(studentPrefab, pickupPrefab, vendingPrefab, deskPrefab, puddlePrefab, spriteLitMat);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return "Sprint 1A Greybox built successfully.";
        }

        private static CoffeeGameplayConfig CreateOrLoadConfig()
        {
            CoffeeGameplayConfig config = AssetDatabase.LoadAssetAtPath<CoffeeGameplayConfig>(ConfigPath);
            if (config == null)
            {
                config = ScriptableObject.CreateInstance<CoffeeGameplayConfig>();
                AssetDatabase.CreateAsset(config, ConfigPath);
            }
            EditorUtility.SetDirty(config);
            return config;
        }

        private static void GeneratePlaceholderSprites()
        {
            EnsureDir(StudentSpritePath);
            EnsureDir(CupSpritePath);
            EnsureDir(PuddleSpritePath);
            EnsureDir(VendingSpritePath);
            EnsureDir(DeskSpritePath);
            EnsureDir(WallSpritePath);
            EnsureDir(ArrowSpritePath);

            SaveStudentSprite(StudentSpritePath);
            SaveCupSprite(CupSpritePath);
            SavePuddleSprite(PuddleSpritePath);
            SaveVendingSprite(VendingSpritePath);
            SaveDeskSprite(DeskSpritePath);
            SaveWallSprite(WallSpritePath);
            SaveArrowSprite(ArrowSpritePath);
        }

        private static void EnsureDir(string assetPath)
        {
            string dir = Path.GetDirectoryName(assetPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
        }

        private static Texture2D CreateBlank64()
        {
            Texture2D tex = new Texture2D(64, 64, TextureFormat.RGBA32, false);
            Color[] clear = new Color[64 * 64];
            tex.SetPixels(clear);
            return tex;
        }

        private static void FillRect(Texture2D tex, int x0, int y0, int w, int h, Color color)
        {
            for (int y = y0; y < y0 + h; y++)
            {
                for (int x = x0; x < x0 + w; x++)
                {
                    if (x >= 0 && x < 64 && y >= 0 && y < 64)
                    {
                        tex.SetPixel(x, y, color);
                    }
                }
            }
        }

        private static void FillEllipse(Texture2D tex, float cx, float cy, float rx, float ry, Color color)
        {
            for (int y = 0; y < 64; y++)
            {
                for (int x = 0; x < 64; x++)
                {
                    float dx = (x - cx) / rx;
                    float dy = (y - cy) / ry;
                    if (dx * dx + dy * dy <= 1f)
                    {
                        tex.SetPixel(x, y, color);
                    }
                }
            }
        }

        private static void WritePng(Texture2D tex, string path)
        {
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
        }

        private static void SaveStudentSprite(string path)
        {
            Texture2D tex = CreateBlank64();
            Color outline = new Color(0.10f, 0.12f, 0.20f, 1f);
            Color hoodie = new Color(0.22f, 0.52f, 0.90f, 1f);
            Color jeans = new Color(0.18f, 0.24f, 0.36f, 1f);
            Color skin = new Color(0.95f, 0.80f, 0.65f, 1f);
            Color hair = new Color(0.28f, 0.18f, 0.10f, 1f);

            // Stopy i nogi (Pivot Bottom Center)
            FillRect(tex, 20, 0, 10, 16, jeans);
            FillRect(tex, 34, 0, 10, 16, jeans);
            // Tułów (bluza)
            FillRect(tex, 15, 14, 34, 24, outline);
            FillRect(tex, 17, 16, 30, 20, hoodie);
            // Głowa i włosy
            FillEllipse(tex, 32, 47, 12, 12, outline);
            FillEllipse(tex, 32, 47, 10, 10, skin);
            FillRect(tex, 22, 50, 20, 9, hair);
            WritePng(tex, path);
        }

        private static void SaveCupSprite(string path)
        {
            Texture2D tex = CreateBlank64();
            Color outline = new Color(0.18f, 0.12f, 0.08f, 1f);
            Color cup = new Color(0.92f, 0.88f, 0.82f, 1f);
            Color sleeve = new Color(0.55f, 0.32f, 0.15f, 1f);
            Color lid = new Color(0.25f, 0.18f, 0.14f, 1f);

            FillRect(tex, 20, 4, 24, 32, outline);
            FillRect(tex, 22, 6, 20, 28, cup);
            FillRect(tex, 22, 14, 20, 11, sleeve);
            FillRect(tex, 18, 34, 28, 6, lid);
            WritePng(tex, path);
        }

        private static void SavePuddleSprite(string path)
        {
            Texture2D tex = CreateBlank64();
            Color edge = new Color(0.24f, 0.13f, 0.06f, 0.88f);
            Color fill = new Color(0.36f, 0.20f, 0.09f, 0.78f);
            Color sheen = new Color(0.62f, 0.44f, 0.28f, 0.55f);

            FillEllipse(tex, 32, 24, 26, 15, edge);
            FillEllipse(tex, 32, 24, 22, 12, fill);
            FillEllipse(tex, 24, 28, 7, 3, sheen);
            WritePng(tex, path);
        }

        private static void SaveVendingSprite(string path)
        {
            Texture2D tex = CreateBlank64();
            Color body = new Color(0.16f, 0.42f, 0.48f, 1f);
            Color frame = new Color(0.10f, 0.18f, 0.22f, 1f);
            Color glass = new Color(0.65f, 0.88f, 0.92f, 1f);
            Color slot = new Color(0.08f, 0.10f, 0.12f, 1f);
            Color accent = new Color(0.95f, 0.62f, 0.20f, 1f);

            FillRect(tex, 8, 0, 48, 62, frame);
            FillRect(tex, 11, 3, 42, 56, body);
            FillRect(tex, 15, 24, 26, 28, glass);
            FillRect(tex, 44, 24, 6, 20, accent);
            FillRect(tex, 16, 8, 32, 10, slot);
            WritePng(tex, path);
        }

        private static void SaveDeskSprite(string path)
        {
            Texture2D tex = CreateBlank64();
            Color outline = new Color(0.20f, 0.14f, 0.08f, 1f);
            Color top = new Color(0.68f, 0.48f, 0.26f, 1f);
            Color front = new Color(0.50f, 0.34f, 0.18f, 1f);
            Color leg = new Color(0.25f, 0.22f, 0.20f, 1f);

            FillRect(tex, 6, 0, 8, 16, leg);
            FillRect(tex, 50, 0, 8, 16, leg);
            FillRect(tex, 4, 12, 56, 28, outline);
            FillRect(tex, 6, 14, 52, 10, front);
            FillRect(tex, 6, 24, 52, 14, top);
            WritePng(tex, path);
        }

        private static void SaveWallSprite(string path)
        {
            Texture2D tex = CreateBlank64();
            Color top = new Color(0.45f, 0.48f, 0.52f, 1f);
            Color front = new Color(0.32f, 0.35f, 0.39f, 1f);
            Color line = new Color(0.22f, 0.24f, 0.27f, 1f);

            FillRect(tex, 0, 0, 64, 64, front);
            FillRect(tex, 0, 32, 64, 32, top);
            FillRect(tex, 0, 30, 64, 3, line);
            FillRect(tex, 0, 0, 64, 3, line);
            WritePng(tex, path);
        }

        private static void SaveArrowSprite(string path)
        {
            Texture2D tex = CreateBlank64();
            Color yellow = new Color(1f, 0.88f, 0.20f, 1f);
            Color outline = new Color(0.20f, 0.14f, 0.02f, 1f);

            for (int x = 16; x < 56; x++)
            {
                int halfH = Mathf.Max(2, (56 - x) / 2);
                int yStart = 32 - halfH;
                int yEnd = 32 + halfH;
                FillRect(tex, x, yStart - 1, 1, yEnd - yStart + 2, outline);
                FillRect(tex, x, yStart, 1, yEnd - yStart, yellow);
            }
            WritePng(tex, path);
        }

        private static GameObject CreateVisualChild(GameObject parent, string spritePath, string sortingLayer, int sortingOrder, Material mat)
        {
            GameObject visual = new GameObject("Visual");
            visual.transform.SetParent(parent.transform, false);
            visual.transform.localPosition = Vector3.zero;

            SpriteRenderer sr = visual.AddComponent<SpriteRenderer>();
            sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
            sr.sortingLayerName = sortingLayer;
            sr.sortingOrder = sortingOrder;
            sr.spriteSortPoint = SpriteSortPoint.Pivot;
            if (mat != null)
            {
                sr.sharedMaterial = mat;
            }
            return visual;
        }

        private static GameObject SavePrefab(GameObject root, string path)
        {
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject BuildCoffeePuddlePrefab(Material mat)
        {
            GameObject root = new GameObject("CoffeePuddle");
            root.layer = LayerMask.NameToLayer("CoffeePuddle");

            CircleCollider2D col = root.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.42f;
            col.offset = new Vector2(0f, 0.35f);

            GameObject visual = CreateVisualChild(root, PuddleSpritePath, "Puddles", 0, mat);
            CoffeePuddle puddle = root.AddComponent<CoffeePuddle>();

            SerializedObject so = new SerializedObject(puddle);
            so.FindProperty("visualRenderer").objectReferenceValue = visual.GetComponent<SpriteRenderer>();
            so.ApplyModifiedPropertiesWithoutUndo();

            return SavePrefab(root, "Assets/Prefabs/CoffeePuddle.prefab");
        }

        private static GameObject BuildCoffeeProjectilePrefab(Material mat)
        {
            GameObject root = new GameObject("CoffeeProjectile");
            root.layer = 0;

            Rigidbody2D rb = root.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            CircleCollider2D col = root.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.16f;
            col.offset = new Vector2(0f, 0.2f);

            GameObject visual = CreateVisualChild(root, CupSpritePath, "Effects", 0, mat);
            visual.transform.localScale = Vector3.one * 0.55f;

            root.AddComponent<CoffeeProjectile>();
            return SavePrefab(root, "Assets/Prefabs/CoffeeProjectile.prefab");
        }

        private static GameObject BuildCoffeePickupPrefab(Material mat)
        {
            GameObject root = new GameObject("CoffeePickup");
            root.layer = LayerMask.NameToLayer("Collectibles");

            CircleCollider2D col = root.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.32f;
            col.offset = new Vector2(0f, 0.25f);

            GameObject visual = CreateVisualChild(root, CupSpritePath, "Props", 0, mat);
            visual.transform.localScale = Vector3.one * 0.72f;

            root.AddComponent<CoffeePickup>();
            return SavePrefab(root, "Assets/Prefabs/CoffeePickup.prefab");
        }

        private static GameObject BuildVendingMachinePrefab(CoffeeGameplayConfig config, Material mat)
        {
            GameObject root = new GameObject("CoffeeVendingMachine");
            root.layer = LayerMask.NameToLayer("Obstacles");

            // Solidny kolider podstawy (dolne ~18% wysokości)
            BoxCollider2D solidCol = root.AddComponent<BoxCollider2D>();
            solidCol.isTrigger = false;
            solidCol.size = new Vector2(0.75f, 0.20f);
            solidCol.offset = new Vector2(0f, 0.10f);

            // Strefa triggera interakcji [E]
            CircleCollider2D interactTrigger = root.AddComponent<CircleCollider2D>();
            interactTrigger.isTrigger = true;
            interactTrigger.radius = 1.05f;
            interactTrigger.offset = new Vector2(0f, 0.25f);

            CreateVisualChild(root, VendingSpritePath, "Props", 0, mat);

            GameObject promptGo = new GameObject("PromptText");
            promptGo.transform.SetParent(root.transform, false);
            promptGo.transform.localPosition = new Vector3(0f, 1.15f, 0f);
            TextMesh tm = promptGo.AddComponent<TextMesh>();
            tm.text = "[E] Kawa (3)";
            tm.fontSize = 36;
            tm.characterSize = 0.06f;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.color = Color.white;
            MeshRenderer mr = promptGo.GetComponent<MeshRenderer>();
            mr.sortingLayerName = "UI_World";
            mr.sortingOrder = 10;

            CoffeeVendingMachine machine = root.AddComponent<CoffeeVendingMachine>();
            SerializedObject so = new SerializedObject(machine);
            so.FindProperty("config").objectReferenceValue = config;
            so.FindProperty("promptText").objectReferenceValue = tm;
            so.ApplyModifiedPropertiesWithoutUndo();

            return SavePrefab(root, "Assets/Prefabs/CoffeeVendingMachine.prefab");
        }

        private static GameObject BuildPushableDeskPrefab(CoffeeGameplayConfig config, Material mat)
        {
            GameObject root = new GameObject("PushableDesk");
            root.layer = LayerMask.NameToLayer("Furniture_Pushable");

            Rigidbody2D rb = root.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.constraints = RigidbodyConstraints2D.FreezeAll;

            // Kolider u podstawy (dolne ~18% wysokości)
            BoxCollider2D col = root.AddComponent<BoxCollider2D>();
            col.size = new Vector2(0.86f, 0.18f);
            col.offset = new Vector2(0f, 0.09f);

            CreateVisualChild(root, DeskSpritePath, "Props", 0, mat);

            PushableFurniture furniture = root.AddComponent<PushableFurniture>();
            SerializedObject so = new SerializedObject(furniture);
            so.FindProperty("config").objectReferenceValue = config;
            so.ApplyModifiedPropertiesWithoutUndo();

            return SavePrefab(root, "Assets/Prefabs/PushableDesk.prefab");
        }

        private static GameObject BuildStudentPrefab(
            CoffeeGameplayConfig config,
            InputActionAsset inputActions,
            GameObject projectilePrefab,
            GameObject puddlePrefab,
            Material mat)
        {
            GameObject root = new GameObject("Student");
            root.layer = LayerMask.NameToLayer("Player");

            Rigidbody2D rb = root.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            // Kolider u stóp (dolne ~18% wysokości sprajta 64x64)
            BoxCollider2D col = root.AddComponent<BoxCollider2D>();
            col.size = new Vector2(0.42f, 0.18f);
            col.offset = new Vector2(0f, 0.09f);

            CreateVisualChild(root, StudentSpritePath, "Props", 0, mat);

            // Prosty wskaźnik kierunku celowania 360° (Greybox)
            GameObject aimGo = new GameObject("AimIndicator");
            aimGo.transform.SetParent(root.transform, false);
            aimGo.transform.localPosition = new Vector3(0.55f, 0.25f, 0f);
            aimGo.transform.localScale = Vector3.one * 0.35f;
            SpriteRenderer aimSr = aimGo.AddComponent<SpriteRenderer>();
            aimSr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArrowSpritePath);
            aimSr.sortingLayerName = "UI_World";
            aimSr.sortingOrder = 5;
            aimSr.spriteSortPoint = SpriteSortPoint.Center;
            if (mat != null)
            {
                aimSr.sharedMaterial = mat;
            }

            GameObject throwOriginGo = new GameObject("ThrowOrigin");
            throwOriginGo.transform.SetParent(root.transform, false);
            throwOriginGo.transform.localPosition = new Vector3(0f, 0.28f, 0f);

            CinemachineImpulseSource impulseSource = root.AddComponent<CinemachineImpulseSource>();
            CaffeineSystem caffeine = root.AddComponent<CaffeineSystem>();
            SerializedObject cafSo = new SerializedObject(caffeine);
            cafSo.FindProperty("config").objectReferenceValue = config;
            cafSo.FindProperty("impulseSource").objectReferenceValue = impulseSource;
            cafSo.ApplyModifiedPropertiesWithoutUndo();

            PlayerController controller = root.AddComponent<PlayerController>();
            SerializedObject ctrlSo = new SerializedObject(controller);
            ctrlSo.FindProperty("config").objectReferenceValue = config;
            ctrlSo.FindProperty("inputActions").objectReferenceValue = inputActions;
            ctrlSo.FindProperty("coffeeProjectilePrefab").objectReferenceValue = projectilePrefab;
            ctrlSo.FindProperty("coffeePuddlePrefab").objectReferenceValue = puddlePrefab;
            ctrlSo.FindProperty("throwOrigin").objectReferenceValue = throwOriginGo.transform;
            ctrlSo.FindProperty("aimIndicator").objectReferenceValue = aimGo.transform;
            ctrlSo.ApplyModifiedPropertiesWithoutUndo();

            return SavePrefab(root, "Assets/Prefabs/Student.prefab");
        }

        private static void BuildSandboxScene(
            GameObject studentPrefab,
            GameObject pickupPrefab,
            GameObject vendingPrefab,
            GameObject deskPrefab,
            GameObject puddlePrefab,
            Material mat)
        {
            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            // Usuń poprzedni kontener Greybox jeśli istnieje (idempotentne uruchamianie)
            GameObject oldRoot = GameObject.Find("Sandbox_Sprint1A");
            if (oldRoot != null)
            {
                Object.DestroyImmediate(oldRoot);
            }

            GameObject root = new GameObject("Sandbox_Sprint1A");

            // Student
            GameObject student = (GameObject)PrefabUtility.InstantiatePrefab(studentPrefab, scene);
            student.transform.SetParent(root.transform);
            student.transform.position = new Vector3(0f, 0f, 0f);

            // Ściany testowe (warstwa Obstacles)
            PlaceWall(root.transform, "Wall_Top", new Vector3(0f, 3.5f, 0f), new Vector2(10f, 1f), mat);
            PlaceWall(root.transform, "Wall_Bottom", new Vector3(0f, -3.5f, 0f), new Vector2(10f, 1f), mat);
            PlaceWall(root.transform, "Wall_Left", new Vector3(-5.0f, 0f, 0f), new Vector2(1f, 7f), mat);
            PlaceWall(root.transform, "Wall_Right", new Vector3(5.0f, 0f, 0f), new Vector2(1f, 7f), mat);
            PlaceWall(root.transform, "Wall_Pillar", new Vector3(2.8f, 1.1f, 0f), new Vector2(1f, 1f), mat);

            // Automat z kawą
            GameObject vending = (GameObject)PrefabUtility.InstantiatePrefab(vendingPrefab, scene);
            vending.transform.SetParent(root.transform);
            vending.transform.position = new Vector3(-3.0f, 2.0f, 0f);

            // Luźne kubki kawy
            GameObject cup1 = (GameObject)PrefabUtility.InstantiatePrefab(pickupPrefab, scene);
            cup1.transform.SetParent(root.transform);
            cup1.transform.position = new Vector3(-1.5f, -1.0f, 0f);

            GameObject cup2 = (GameObject)PrefabUtility.InstantiatePrefab(pickupPrefab, scene);
            cup2.transform.SetParent(root.transform);
            cup2.transform.position = new Vector3(1.5f, -1.2f, 0f);

            // Przesuwane biurka (taranowanie na booście)
            GameObject desk1 = (GameObject)PrefabUtility.InstantiatePrefab(deskPrefab, scene);
            desk1.transform.SetParent(root.transform);
            desk1.transform.position = new Vector3(1.2f, 0.8f, 0f);

            GameObject desk2 = (GameObject)PrefabUtility.InstantiatePrefab(deskPrefab, scene);
            desk2.transform.SetParent(root.transform);
            desk2.transform.position = new Vector3(-1.4f, 0.8f, 0f);

            // Jedna przykładowa plama kawy na starcie do testu wizualnego Y-Sorting/Puddles
            GameObject puddle = (GameObject)PrefabUtility.InstantiatePrefab(puddlePrefab, scene);
            puddle.transform.SetParent(root.transform);
            puddle.transform.position = new Vector3(0.0f, -1.8f, 0f);

            // HUD debugowy
            GameObject hudGo = new GameObject("SandboxDebugHUD");
            hudGo.transform.SetParent(root.transform);
            SandboxDebugHUD hud = hudGo.AddComponent<SandboxDebugHUD>();
            SerializedObject hudSo = new SerializedObject(hud);
            hudSo.FindProperty("caffeineSystem").objectReferenceValue = student.GetComponent<CaffeineSystem>();
            hudSo.FindProperty("playerController").objectReferenceValue = student.GetComponent<PlayerController>();
            hudSo.ApplyModifiedPropertiesWithoutUndo();

            // Kamera Cinemachine + Impulse Listener
            Camera mainCam = Camera.main;
            if (mainCam != null)
            {
                if (mainCam.GetComponent<CinemachineBrain>() == null)
                {
                    mainCam.gameObject.AddComponent<CinemachineBrain>();
                }
            }

            GameObject cmCamGo = GameObject.Find("CM_StudentCamera");
            if (cmCamGo != null)
            {
                Object.DestroyImmediate(cmCamGo);
            }

            cmCamGo = new GameObject("CM_StudentCamera");
            cmCamGo.transform.SetParent(root.transform);
            cmCamGo.transform.position = new Vector3(0f, 0f, -10f);

            CinemachineCamera cmCam = cmCamGo.AddComponent<CinemachineCamera>();
            cmCam.Target.TrackingTarget = student.transform;
            cmCam.Lens.OrthographicSize = 2.8125f; // 360px / (2 * 64 PPU)

            CinemachinePositionComposer composer = cmCamGo.AddComponent<CinemachinePositionComposer>();
            composer.CameraDistance = 10f;
            composer.Damping = new Vector3(0.25f, 0.25f, 0f);

            cmCamGo.AddComponent<CinemachineImpulseListener>();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        private static void PlaceWall(Transform parent, string name, Vector3 pos, Vector2 size, Material mat)
        {
            GameObject wall = new GameObject(name);
            wall.transform.SetParent(parent, false);
            wall.transform.position = pos;
            wall.layer = LayerMask.NameToLayer("Obstacles");

            SpriteRenderer sr = wall.AddComponent<SpriteRenderer>();
            sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(WallSpritePath);
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = size;
            sr.sortingLayerName = "Walls";
            sr.sortingOrder = 0;
            sr.spriteSortPoint = SpriteSortPoint.Center;
            if (mat != null)
            {
                sr.sharedMaterial = mat;
            }

            BoxCollider2D col = wall.AddComponent<BoxCollider2D>();
            col.size = size;
            col.offset = new Vector2(0f, size.y * 0.5f);
        }
    }
}
