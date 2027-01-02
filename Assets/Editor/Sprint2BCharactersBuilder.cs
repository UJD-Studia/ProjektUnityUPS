using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UcieczkaPrzedSesja.Player;

namespace UcieczkaPrzedSesja.EditorTools
{
    /// <summary>
    /// Buduje klipy animacji (.anim), kontrolery Animator z 2D Simple Directional Blend Tree (5 = 8),
    /// podmienia wizualizację Studenta w Student.prefab oraz tworzy bazowe prefaby wykładowców i Dziekana.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class Sprint2BCharactersBuilder
    {
        private const string SpriteLitMatPath = "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Lit-Default.mat";
        private const string StudentPrefabPath = "Assets/Prefabs/Student.prefab";

        private static readonly (string code, Vector2 pos)[] Directions =
        {
            ("S", new Vector2(0f, -1f)),
            ("SE", new Vector2(0.7071f, -0.7071f)),
            ("E", new Vector2(1f, 0f)),
            ("NE", new Vector2(0.7071f, 0.7071f)),
            ("N", new Vector2(0f, 1f))
        };

        private sealed class CharacterBuildSpec
        {
            public string FolderName;
            public string FilePrefix;
            public string MoveStateName;
            public string MoveSheetSuffix;
            public string ActionStateName;
            public string ActionSheetSuffix;
            public float IdleFps;
            public float MoveFps;
            public float ActionFps;
            public bool ActionLoops;
            public Vector2 ColliderSize;
            public string VisualPrefabPath;
        }

        [MenuItem("Ucieczka przed Sesja/Build Sprint 2B Characters")]
        public static string BuildAll()
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            Material spriteLitMat = AssetDatabase.LoadAssetAtPath<Material>(SpriteLitMatPath);
            if (spriteLitMat == null)
            {
                return "ERROR: Nie znaleziono materiału Sprite-Lit-Default.";
            }

            CharacterBuildSpec[] specs =
            {
                new CharacterBuildSpec
                {
                    FolderName = "Student",
                    FilePrefix = "student",
                    MoveStateName = "Run",
                    MoveSheetSuffix = "run",
                    ActionStateName = "Throw",
                    ActionSheetSuffix = "throw",
                    IdleFps = 4f,
                    MoveFps = 10f,
                    ActionFps = 12f,
                    ActionLoops = false,
                    ColliderSize = new Vector2(0.42f, 0.18f),
                    VisualPrefabPath = null
                },
                new CharacterBuildSpec
                {
                    FolderName = "LecturerPatrol",
                    FilePrefix = "lecturer_patrol",
                    MoveStateName = "Walk",
                    MoveSheetSuffix = "walk",
                    ActionStateName = "Slip",
                    ActionSheetSuffix = "slip",
                    IdleFps = 4f,
                    MoveFps = 7f,
                    ActionFps = 8f,
                    ActionLoops = false,
                    ColliderSize = new Vector2(0.42f, 0.18f),
                    VisualPrefabPath = "Assets/Prefabs/LecturerPatrol_Visual.prefab"
                },
                new CharacterBuildSpec
                {
                    FolderName = "LecturerStrict",
                    FilePrefix = "lecturer_strict",
                    MoveStateName = "Walk",
                    MoveSheetSuffix = "walk",
                    ActionStateName = "Slip",
                    ActionSheetSuffix = "slip",
                    IdleFps = 4f,
                    MoveFps = 7f,
                    ActionFps = 8f,
                    ActionLoops = false,
                    ColliderSize = new Vector2(0.42f, 0.18f),
                    VisualPrefabPath = "Assets/Prefabs/LecturerStrict_Visual.prefab"
                },
                new CharacterBuildSpec
                {
                    FolderName = "DeanBoss",
                    FilePrefix = "dean_boss",
                    MoveStateName = "Walk",
                    MoveSheetSuffix = "walk",
                    ActionStateName = "Slip",
                    ActionSheetSuffix = "slip",
                    IdleFps = 4f,
                    MoveFps = 6f,
                    ActionFps = 8f,
                    ActionLoops = false,
                    ColliderSize = new Vector2(0.50f, 0.20f),
                    VisualPrefabPath = "Assets/Prefabs/DeanBoss_Visual.prefab"
                }
            };

            List<string> report = new List<string>();
            for (int i = 0; i < specs.Length; i++)
            {
                CharacterBuildSpec spec = specs[i];
                AnimatorController controller = BuildCharacterAnimations(spec, out Sprite idleSouthFirst);
                if (controller == null || idleSouthFirst == null)
                {
                    return $"ERROR: Nie udało się zbudować animacji dla {spec.FolderName}.";
                }

                if (spec.FolderName == "Student")
                {
                    UpdateStudentPrefab(controller, idleSouthFirst, spriteLitMat);
                    report.Add("Student.prefab updated");
                }
                else
                {
                    BuildLecturerVisualPrefab(spec, controller, idleSouthFirst, spriteLitMat);
                    report.Add($"{Path.GetFileName(spec.VisualPrefabPath)} created");
                }
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return "Sprint 2B OK: " + string.Join(", ", report);
        }

        private static AnimatorController BuildCharacterAnimations(CharacterBuildSpec spec, out Sprite idleSouthFirst)
        {
            idleSouthFirst = null;
            string animDir = $"Assets/Animations/{spec.FolderName}";
            EnsureFolder(animDir);

            string idleSheetPath = $"Assets/Art/Characters/{spec.FolderName}/{spec.FilePrefix}_idle_sheet.png";
            string moveSheetPath = $"Assets/Art/Characters/{spec.FolderName}/{spec.FilePrefix}_{spec.MoveSheetSuffix}_sheet.png";
            string actionSheetPath = $"Assets/Art/Characters/{spec.FolderName}/{spec.FilePrefix}_{spec.ActionSheetSuffix}_sheet.png";

            Dictionary<string, List<Sprite>> idleSprites = LoadAndSortSheetSprites(idleSheetPath, $"{spec.FilePrefix}_idle_sheet");
            Dictionary<string, List<Sprite>> moveSprites = LoadAndSortSheetSprites(moveSheetPath, $"{spec.FilePrefix}_{spec.MoveSheetSuffix}_sheet");
            Dictionary<string, List<Sprite>> actionSprites = LoadAndSortSheetSprites(actionSheetPath, $"{spec.FilePrefix}_{spec.ActionSheetSuffix}_sheet");

            if (idleSprites.Count < 5 || moveSprites.Count < 5 || actionSprites.Count < 5)
            {
                Debug.LogError($"[Sprint2B] Brakuje kierunków w arkuszach dla {spec.FolderName}. " +
                               $"Idle={idleSprites.Count}, Move={moveSprites.Count}, Action={actionSprites.Count}");
                return null;
            }

            idleSouthFirst = idleSprites["S"][0];

            AnimationClip[] idleClips = new AnimationClip[Directions.Length];
            AnimationClip[] moveClips = new AnimationClip[Directions.Length];
            AnimationClip[] actionClips = new AnimationClip[Directions.Length];

            for (int i = 0; i < Directions.Length; i++)
            {
                string dirCode = Directions[i].code;
                idleClips[i] = CreateOrUpdateClip(
                    $"{animDir}/{spec.FolderName}_Idle_{dirCode}.anim",
                    idleSprites[dirCode],
                    spec.IdleFps,
                    true);

                moveClips[i] = CreateOrUpdateClip(
                    $"{animDir}/{spec.FolderName}_{spec.MoveStateName}_{dirCode}.anim",
                    moveSprites[dirCode],
                    spec.MoveFps,
                    true);

                actionClips[i] = CreateOrUpdateClip(
                    $"{animDir}/{spec.FolderName}_{spec.ActionStateName}_{dirCode}.anim",
                    actionSprites[dirCode],
                    spec.ActionFps,
                    spec.ActionLoops);
            }

            string controllerPath = $"{animDir}/{spec.FolderName}.controller";
            if (AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath) != null)
            {
                AssetDatabase.DeleteAsset(controllerPath);
            }

            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
            controller.AddParameter("DirX", AnimatorControllerParameterType.Float);
            controller.AddParameter("DirY", AnimatorControllerParameterType.Float);
            controller.AddParameter("IsMoving", AnimatorControllerParameterType.Bool);
            controller.AddParameter(spec.ActionStateName, AnimatorControllerParameterType.Trigger);

            AnimatorStateMachine rootSm = controller.layers[0].stateMachine;

            AnimatorState idleState = CreateBlendTreeState(controller, rootSm, "Idle", idleClips, new Vector3(260f, 80f, 0f));
            AnimatorState moveState = CreateBlendTreeState(controller, rootSm, spec.MoveStateName, moveClips, new Vector3(520f, 80f, 0f));
            AnimatorState actionState = CreateBlendTreeState(controller, rootSm, spec.ActionStateName, actionClips, new Vector3(390f, 220f, 0f));

            rootSm.defaultState = idleState;

            // Idle <-> Run/Walk
            AnimatorStateTransition toMove = idleState.AddTransition(moveState);
            toMove.hasExitTime = false;
            toMove.duration = 0f;
            toMove.AddCondition(AnimatorConditionMode.If, 0f, "IsMoving");

            AnimatorStateTransition toIdle = moveState.AddTransition(idleState);
            toIdle.hasExitTime = false;
            toIdle.duration = 0f;
            toIdle.AddCondition(AnimatorConditionMode.IfNot, 0f, "IsMoving");

            // Any State -> Throw/Slip
            AnimatorStateTransition toAction = rootSm.AddAnyStateTransition(actionState);
            toAction.hasExitTime = false;
            toAction.duration = 0f;
            toAction.canTransitionToSelf = false;
            toAction.AddCondition(AnimatorConditionMode.If, 0f, spec.ActionStateName);

            // Throw/Slip -> Run/Walk albo Idle po zakończeniu klipu
            AnimatorStateTransition actionToMove = actionState.AddTransition(moveState);
            actionToMove.hasExitTime = true;
            actionToMove.exitTime = 1f;
            actionToMove.duration = 0f;
            actionToMove.AddCondition(AnimatorConditionMode.If, 0f, "IsMoving");

            AnimatorStateTransition actionToIdle = actionState.AddTransition(idleState);
            actionToIdle.hasExitTime = true;
            actionToIdle.exitTime = 1f;
            actionToIdle.duration = 0f;
            actionToIdle.AddCondition(AnimatorConditionMode.IfNot, 0f, "IsMoving");

            EditorUtility.SetDirty(controller);
            return controller;
        }

        private static AnimatorState CreateBlendTreeState(
            AnimatorController controller,
            AnimatorStateMachine sm,
            string stateName,
            AnimationClip[] clips,
            Vector3 position)
        {
            AnimatorState state = sm.AddState(stateName, position);
            BlendTree tree = new BlendTree
            {
                name = $"{stateName}_BlendTree",
                blendType = BlendTreeType.SimpleDirectional2D,
                blendParameter = "DirX",
                blendParameterY = "DirY",
                useAutomaticThresholds = false
            };

            AssetDatabase.AddObjectToAsset(tree, controller);

            for (int i = 0; i < Directions.Length; i++)
            {
                tree.AddChild(clips[i], Directions[i].pos);
            }

            state.motion = tree;
            return state;
        }

        private static AnimationClip CreateOrUpdateClip(string clipPath, List<Sprite> frames, float fps, bool loop)
        {
            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
            bool isNew = clip == null;
            if (isNew)
            {
                clip = new AnimationClip();
            }
            else
            {
                clip.ClearCurves();
            }

            clip.frameRate = fps;

            EditorCurveBinding binding = new EditorCurveBinding
            {
                type = typeof(SpriteRenderer),
                path = string.Empty,
                propertyName = "m_Sprite"
            };

            ObjectReferenceKeyframe[] keys = new ObjectReferenceKeyframe[frames.Count];
            for (int i = 0; i < frames.Count; i++)
            {
                keys[i] = new ObjectReferenceKeyframe
                {
                    time = i / fps,
                    value = frames[i]
                };
            }

            AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);

            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            settings.stopTime = frames.Count / fps;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            if (isNew)
            {
                AssetDatabase.CreateAsset(clip, clipPath);
            }
            else
            {
                EditorUtility.SetDirty(clip);
            }

            return clip;
        }

        private static Dictionary<string, List<Sprite>> LoadAndSortSheetSprites(string assetPath, string fileName)
        {
            Object[] all = AssetDatabase.LoadAllAssetsAtPath(assetPath);
            Dictionary<string, SortedDictionary<int, Sprite>> bucket = new Dictionary<string, SortedDictionary<int, Sprite>>();

            for (int i = 0; i < all.Length; i++)
            {
                if (!(all[i] is Sprite sprite))
                {
                    continue;
                }

                string prefix = fileName + "_";
                if (!sprite.name.StartsWith(prefix))
                {
                    continue;
                }

                string tail = sprite.name.Substring(prefix.Length);
                int lastUnderscore = tail.LastIndexOf('_');
                if (lastUnderscore <= 0)
                {
                    continue;
                }

                string dirCode = tail.Substring(0, lastUnderscore);
                if (!int.TryParse(tail.Substring(lastUnderscore + 1), out int frameIndex))
                {
                    continue;
                }

                if (!bucket.TryGetValue(dirCode, out SortedDictionary<int, Sprite> frames))
                {
                    frames = new SortedDictionary<int, Sprite>();
                    bucket[dirCode] = frames;
                }

                frames[frameIndex] = sprite;
            }

            Dictionary<string, List<Sprite>> result = new Dictionary<string, List<Sprite>>();
            foreach (KeyValuePair<string, SortedDictionary<int, Sprite>> pair in bucket)
            {
                result[pair.Key] = new List<Sprite>(pair.Value.Values);
            }

            return result;
        }

        private static void UpdateStudentPrefab(AnimatorController controller, Sprite idleSouth, Material spriteLitMat)
        {
            GameObject root = PrefabUtility.LoadPrefabContents(StudentPrefabPath);
            try
            {
                PlayerController pc = root.GetComponent<PlayerController>();
                Transform visualTf = root.transform.Find("Visual");
                if (visualTf == null)
                {
                    GameObject vGo = new GameObject("Visual");
                    vGo.transform.SetParent(root.transform, false);
                    visualTf = vGo.transform;
                }

                visualTf.localPosition = Vector3.zero;
                visualTf.localRotation = Quaternion.identity;
                visualTf.localScale = Vector3.one;

                SpriteRenderer sr = visualTf.GetComponent<SpriteRenderer>();
                if (sr == null)
                {
                    sr = visualTf.gameObject.AddComponent<SpriteRenderer>();
                }

                sr.sprite = idleSouth;
                sr.sharedMaterial = spriteLitMat;
                sr.sortingLayerName = "Props";
                sr.sortingOrder = 0;
                sr.spriteSortPoint = SpriteSortPoint.Pivot;
                sr.flipX = false;

                Animator anim = visualTf.GetComponent<Animator>();
                if (anim == null)
                {
                    anim = visualTf.gameObject.AddComponent<Animator>();
                }

                anim.runtimeAnimatorController = controller;

                StudentAnimatorView view = visualTf.GetComponent<StudentAnimatorView>();
                if (view == null)
                {
                    view = visualTf.gameObject.AddComponent<StudentAnimatorView>();
                }

                SerializedObject so = new SerializedObject(view);
                so.FindProperty("playerController").objectReferenceValue = pc;
                so.FindProperty("animator").objectReferenceValue = anim;
                so.FindProperty("spriteRenderer").objectReferenceValue = sr;
                so.ApplyModifiedPropertiesWithoutUndo();

                PrefabUtility.SaveAsPrefabAsset(root, StudentPrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static void BuildLecturerVisualPrefab(
            CharacterBuildSpec spec,
            AnimatorController controller,
            Sprite idleSouth,
            Material spriteLitMat)
        {
            GameObject root = new GameObject(Path.GetFileNameWithoutExtension(spec.VisualPrefabPath));
            int lecturersLayer = LayerMask.NameToLayer("Lecturers");
            root.layer = lecturersLayer >= 0 ? lecturersLayer : 0;

            Rigidbody2D rb = root.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            // Kolider wyłącznie u stóp (dolne 15-20% wysokości 64x64) pod Y-Sorting 3/4 Top-Down.
            BoxCollider2D col = root.AddComponent<BoxCollider2D>();
            col.size = spec.ColliderSize;
            col.offset = new Vector2(0f, spec.ColliderSize.y * 0.5f);

            GameObject visual = new GameObject("Visual");
            visual.transform.SetParent(root.transform, false);
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localRotation = Quaternion.identity;
            visual.transform.localScale = Vector3.one;

            SpriteRenderer sr = visual.AddComponent<SpriteRenderer>();
            sr.sprite = idleSouth;
            sr.sharedMaterial = spriteLitMat;
            sr.sortingLayerName = "Props";
            sr.sortingOrder = 0;
            sr.spriteSortPoint = SpriteSortPoint.Pivot;

            Animator anim = visual.AddComponent<Animator>();
            anim.runtimeAnimatorController = controller;

            PrefabUtility.SaveAsPrefabAsset(root, spec.VisualPrefabPath);
            Object.DestroyImmediate(root);
        }

        private static void EnsureFolder(string assetFolderPath)
        {
            if (AssetDatabase.IsValidFolder(assetFolderPath))
            {
                return;
            }

            string normalized = assetFolderPath.Replace('\\', '/');
            string[] parts = normalized.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = $"{current}/{parts[i]}";
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, parts[i]);
                }

                current = next;
            }
        }
    }
}
