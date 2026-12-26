#if UNITY_EDITOR
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using BDMiniWarriors.Characters;
using BDMiniWarriors.Core;
using BDMiniWarriors.Domain.Characters;
using BDMiniWarriors.Domain.Maps;
using BDMiniWarriors.Domain.Weapons;
using BDMiniWarriors.Maps;
using BDMiniWarriors.Runtime;
using BDMiniWarriors.Weapons;

namespace BDMiniWarriors.EditorTools
{
    /// <summary>
    /// One-click / CLI-invocable Unity 6.7 LTS bootstrapper for BD MINI WARRIORS.
    /// Creates all 7 scenes, ScriptableObject catalogs (9 chars, 8 maps, 6 weapons),
    /// Sorting Layers, Physics2D layers, Android landscape settings (com.bdmini.warriors),
    /// and debug/release APK build pipelines with SHA-256 checksum output.
    /// </summary>
    public static class ProjectBootstrapper
    {
        private const string ScenesDir = "Assets/BDMiniWarriors/Scenes";
        private const string SoCharsDir = "Assets/BDMiniWarriors/ScriptableObjects/Characters";
        private const string SoMapsDir = "Assets/BDMiniWarriors/ScriptableObjects/Maps";
        private const string SoWeaponsDir = "Assets/BDMiniWarriors/ScriptableObjects/Weapons";
        private const string AndroidDebugApkPath = "Builds/Android/BD_MINI_WARRIORS-debug.apk";
        private const string AndroidReleaseApkPath = "Builds/Android/BD_MINI_WARRIORS-release.apk";

        private static readonly string[] RequiredSortingLayers = new string[]
        {
            "BackgroundFar",
            "BackgroundMid",
            "GameplayBack",
            "Characters",
            "Projectiles",
            "GameplayFront",
            "Foreground",
            "UI"
        };

        private static readonly string[] RequiredPhysicsLayers = new string[]
        {
            "Player",
            "Enemy",
            "Projectile",
            "Pickup",
            "Platform",
            "Hazard",
            "Trigger"
        };

        [MenuItem("BD Mini Warriors/1. Resolve Compatible Packages (Unity 6.7 LTS)")]
        public static void ResolveCompatiblePackages()
        {
            string[] packages = new string[]
            {
                "com.unity.feature.2d",
                "com.unity.render-pipelines.universal",
                "com.unity.inputsystem",
                "com.unity.netcode.gameobjects",
                "com.unity.transport",
                "com.unity.test-framework",
                "com.unity.ugui"
            };
            Debug.Log("[BDMW Bootstrap] Queuing Package Manager resolution for current Editor (" + Application.unityVersion + ")...");
            foreach (string pkg in packages)
            {
                AddRequest req = Client.Add(pkg);
                while (!req.IsCompleted)
                {
                    System.Threading.Thread.Sleep(50);
                }
                if (req.Status == StatusCode.Success)
                {
                    Debug.Log("[BDMW Bootstrap] Resolved " + req.Result.packageId);
                }
                else
                {
                    Debug.LogWarning("[BDMW Bootstrap] Could not resolve " + pkg + ": " + (req.Error != null ? req.Error.message : "unknown"));
                }
            }
            AssetDatabase.Refresh();
        }

        [MenuItem("BD Mini Warriors/2. Bootstrap All Scenes, Assets & Android Settings")]
        public static void BootstrapProject()
        {
            EnsureFolder(ScenesDir);
            EnsureFolder(SoCharsDir);
            EnsureFolder(SoMapsDir);
            EnsureFolder(SoWeaponsDir);

            ConfigureLayersAndSorting();
            ConfigureAndroidPlayerSettings();
            GenerateScriptableObjects();
            CreateAllScenesAndBuildSettings();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[BDMW Bootstrap] Complete! All 7 scenes, 9 character assets, 8 map assets, 6 weapon assets, layers, and Android settings configured.");
        }

        [MenuItem("BD Mini Warriors/3. Build Android Debug APK")]
        public static void BuildDebugApk()
        {
            BootstrapProject();
            string outDir = Path.GetDirectoryName(AndroidDebugApkPath);
            if (!string.IsNullOrEmpty(outDir) && !Directory.Exists(outDir)) Directory.CreateDirectory(outDir);

            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            EditorUserBuildSettings.development = true;
            EditorUserBuildSettings.allowDebugging = true;
            EditorUserBuildSettings.buildAppBundle = false;

            BuildPlayerOptions opts = new BuildPlayerOptions
            {
                scenes = GetBuildScenePaths(),
                locationPathName = AndroidDebugApkPath,
                target = BuildTarget.Android,
                options = BuildOptions.Development | BuildOptions.AllowDebugging
            };

            BuildReport report = BuildPipeline.BuildPlayer(opts);
            WriteBuildReport(report, AndroidDebugApkPath);
        }

        [MenuItem("BD Mini Warriors/4. Build Android Release APK (Uses Env Keystore)")]
        public static void BuildReleaseApk()
        {
            string keystorePath = Environment.GetEnvironmentVariable("BDMW_KEYSTORE_PATH");
            string keystorePass = Environment.GetEnvironmentVariable("BDMW_KEYSTORE_PASS");
            string keyAlias = Environment.GetEnvironmentVariable("BDMW_KEY_ALIAS");
            string keyPass = Environment.GetEnvironmentVariable("BDMW_KEY_PASS");

            if (string.IsNullOrEmpty(keystorePath) || !File.Exists(keystorePath) || string.IsNullOrEmpty(keystorePass))
            {
                Debug.LogError("[BDMW Build] Release keystore env vars (BDMW_KEYSTORE_PATH, BDMW_KEYSTORE_PASS, BDMW_KEY_ALIAS, BDMW_KEY_PASS) are not configured. Never fabricate credentials — use BuildDebugApk or provide a secure keystore.");
                return;
            }

            BootstrapProject();
            PlayerSettings.Android.useCustomKeystore = true;
            PlayerSettings.Android.keystoreName = keystorePath;
            PlayerSettings.Android.keystorePass = keystorePass;
            PlayerSettings.Android.keyaliasName = keyAlias;
            PlayerSettings.Android.keyaliasPass = keyPass;

            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            EditorUserBuildSettings.development = false;
            EditorUserBuildSettings.buildAppBundle = false;

            BuildPlayerOptions opts = new BuildPlayerOptions
            {
                scenes = GetBuildScenePaths(),
                locationPathName = AndroidReleaseApkPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(opts);
            WriteBuildReport(report, AndroidReleaseApkPath);
        }

        private static void ConfigureAndroidPlayerSettings()
        {
            PlayerSettings.companyName = "BD Mini Warriors Team";
            PlayerSettings.productName = GameRules.GameTitle;
            PlayerSettings.bundleVersion = GameplayConstants.BuildVersion;

            NamedBuildTarget androidTarget = NamedBuildTarget.Android;
            PlayerSettings.SetApplicationIdentifier(androidTarget, GameRules.AndroidApplicationId);
            PlayerSettings.SetScriptingBackend(androidTarget, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.Android.bundleVersionCode = 1;
            PlayerSettings.Android.forceInternetPermission = false; // Offline + local LAN scope!

            // Landscape left/right only.
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;

            // Never impose an arbitrary APK MB cap or force low-quality stripping.
            PlayerSettings.stripEngineCode = false;
            QualitySettings.vSyncCount = 0;
        }

        private static void ConfigureLayersAndSorting()
        {
            UnityEngine.Object[] tmAssets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
            if (tmAssets == null || tmAssets.Length == 0) return;
            SerializedObject tagManager = new SerializedObject(tmAssets[0]);

            // Sorting layers.
            SerializedProperty sortingLayers = tagManager.FindProperty("m_SortingLayers");
            foreach (string layerName in RequiredSortingLayers)
            {
                if (!HasSortingLayer(sortingLayers, layerName))
                {
                    int idx = sortingLayers.arraySize;
                    sortingLayers.InsertArrayElementAtIndex(idx);
                    SerializedProperty elem = sortingLayers.GetArrayElementAtIndex(idx);
                    elem.FindPropertyRelative("name").stringValue = layerName;
                    elem.FindPropertyRelative("uniqueID").intValue = Animator.StringToHash(layerName);
                }
            }

            // User physics layers (slots 8..31).
            SerializedProperty layersProp = tagManager.FindProperty("layers");
            int nextSlot = 8;
            foreach (string pLayer in RequiredPhysicsLayers)
            {
                bool exists = false;
                for (int i = 0; i < layersProp.arraySize; i++)
                {
                    if (layersProp.GetArrayElementAtIndex(i).stringValue == pLayer)
                    {
                        exists = true;
                        break;
                    }
                }
                if (exists) continue;
                while (nextSlot < 32 && !string.IsNullOrEmpty(layersProp.GetArrayElementAtIndex(nextSlot).stringValue))
                {
                    nextSlot++;
                }
                if (nextSlot < 32)
                {
                    layersProp.GetArrayElementAtIndex(nextSlot).stringValue = pLayer;
                    nextSlot++;
                }
            }

            tagManager.ApplyModifiedProperties();
        }

        private static bool HasSortingLayer(SerializedProperty sortingLayers, string name)
        {
            for (int i = 0; i < sortingLayers.arraySize; i++)
            {
                if (sortingLayers.GetArrayElementAtIndex(i).FindPropertyRelative("name").stringValue == name)
                {
                    return true;
                }
            }
            return false;
        }

        private static void GenerateScriptableObjects()
        {
            foreach (CharacterSpec c in CharacterRosterData.GetAll())
            {
                string path = SoCharsDir + "/Character_" + c.Id + ".asset";
                CharacterDefinition def = AssetDatabase.LoadAssetAtPath<CharacterDefinition>(path);
                if (def == null)
                {
                    def = ScriptableObject.CreateInstance<CharacterDefinition>();
                    AssetDatabase.CreateAsset(def, path);
                }
                def.Id = c.Id;
                def.DisplayNameEnglish = c.DisplayNameEnglish;
                def.DisplayNameBangla = c.DisplayNameBangla;
                def.GameplayDescription = c.DescriptionEnglish;
                def.MaxHealth = c.MaxHealth;
                def.MoveSpeed = c.MoveSpeed;
                def.JumpForce = c.JumpForce;
                def.JetpackFuelSeconds = c.JetpackFuelSeconds;
                def.Portrait = Resources.Load<Sprite>(c.PortraitResourceKey);
                EditorUtility.SetDirty(def);
            }

            foreach (MapSpec m in MapCatalogData.GetAll())
            {
                string path = SoMapsDir + "/Map_" + m.Id + ".asset";
                MapDefinition def = AssetDatabase.LoadAssetAtPath<MapDefinition>(path);
                if (def == null)
                {
                    def = ScriptableObject.CreateInstance<MapDefinition>();
                    AssetDatabase.CreateAsset(def, path);
                }
                def.Id = m.Id;
                def.DisplayNameEnglish = m.DisplayNameEnglish;
                def.DisplayNameBangla = m.DisplayNameBangla;
                def.EnvironmentBrief = m.EnvironmentBriefEnglish;
                def.RecommendedAiCount = m.RecommendedAiCount;
                def.Scene = new SceneAssetReference { SceneName = SceneNames.Gameplay };
                def.Preview = Resources.Load<Sprite>(m.Atmosphere.FarParallaxKey);
                EditorUtility.SetDirty(def);
            }

            foreach (WeaponSpec w in WeaponCatalogData.GetAll())
            {
                string path = SoWeaponsDir + "/Weapon_" + w.Id + ".asset";
                WeaponDefinition def = AssetDatabase.LoadAssetAtPath<WeaponDefinition>(path);
                if (def == null)
                {
                    def = ScriptableObject.CreateInstance<WeaponDefinition>();
                    AssetDatabase.CreateAsset(def, path);
                }
                def.Id = w.Id;
                def.DisplayNameEnglish = w.DisplayNameEnglish;
                def.DisplayNameBangla = w.DisplayNameBangla;
                def.Damage = w.DamagePerProjectile;
                def.FireInterval = w.FireIntervalSeconds;
                def.ReloadSeconds = w.ReloadSeconds;
                def.MagazineSize = w.MagazineSize;
                def.ProjectileSpeed = w.ProjectileSpeed;
                def.Icon = Resources.Load<Sprite>(w.SpriteResourceKey);
                EditorUtility.SetDirty(def);
            }
        }

        private static void CreateAllScenesAndBuildSettings()
        {
            CreateScene<BootSceneController>(SceneNames.Boot, false);
            CreateScene<MainMenuController>(SceneNames.MainMenu, false);
            CreateScene<CharacterSelectController>(SceneNames.CharacterSelect, false);
            CreateScene<LanLobbyController>(SceneNames.LanLobby, false);
            CreateScene<GameplaySceneController>(SceneNames.Gameplay, true);
            CreateScene<ResultsController>(SceneNames.Results, false);
            CreateScene<GameplaySceneController>(SceneNames.Training, true);

            string[] paths = GetBuildScenePaths();
            EditorBuildSettingsScene[] scenes = new EditorBuildSettingsScene[paths.Length];
            for (int i = 0; i < paths.Length; i++)
            {
                scenes[i] = new EditorBuildSettingsScene(paths[i], true);
            }
            EditorBuildSettings.scenes = scenes;
        }

        private static string[] GetBuildScenePaths()
        {
            return new string[]
            {
                ScenesDir + "/" + SceneNames.Boot + ".unity",
                ScenesDir + "/" + SceneNames.MainMenu + ".unity",
                ScenesDir + "/" + SceneNames.CharacterSelect + ".unity",
                ScenesDir + "/" + SceneNames.LanLobby + ".unity",
                ScenesDir + "/" + SceneNames.Gameplay + ".unity",
                ScenesDir + "/" + SceneNames.Results + ".unity",
                ScenesDir + "/" + SceneNames.Training + ".unity"
            };
        }

        private static void CreateScene<TController>(string sceneName, bool orthoGameplayCamera) where TController : MonoBehaviour
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            Camera cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = orthoGameplayCamera ? 6.2f : 5.0f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.05f, 0.08f, 0.16f, 1f);
            camGo.transform.position = new Vector3(0f, 0f, -10f);
            camGo.AddComponent<AudioListener>();

            GameObject ctrlGo = new GameObject(sceneName + "_Controller");
            ctrlGo.AddComponent<TController>();

            string fullPath = ScenesDir + "/" + sceneName + ".unity";
            EditorSceneManager.SaveScene(scene, fullPath);
        }

        private static void WriteBuildReport(BuildReport report, string apkPath)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("# BD MINI WARRIORS — Android Build Report");
            sb.AppendLine("Timestamp (UTC): " + DateTime.UtcNow.ToString("u"));
            sb.AppendLine("Unity Version: " + Application.unityVersion);
            sb.AppendLine("Result: " + report.summary.result);
            sb.AppendLine("Total Errors: " + report.summary.totalErrors);
            sb.AppendLine("Total Warnings: " + report.summary.totalWarnings);
            sb.AppendLine("Output Size Bytes: " + report.summary.totalSize);
            sb.AppendLine("Application ID: " + GameRules.AndroidApplicationId);
            if (File.Exists(apkPath))
            {
                using (FileStream fs = File.OpenRead(apkPath))
                using (SHA256 sha = SHA256.Create())
                {
                    byte[] hash = sha.ComputeHash(fs);
                    sb.AppendLine("APK SHA-256: " + BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant());
                }
            }
            string reportPath = "Builds/Android/BUILD_REPORT.md";
            File.WriteAllText(reportPath, sb.ToString());
            Debug.Log("[BDMW Build] Report saved to " + reportPath + " — Result: " + report.summary.result);
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace("\\", "/");
            string name = Path.GetFileName(path);
            if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, name);
        }
    }
}
#endif
