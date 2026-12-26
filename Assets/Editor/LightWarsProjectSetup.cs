using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

namespace LightWars.Editor
{
    public static class LightWarsProjectSetup
    {
        [MenuItem("Light Wars/Setup Complete Project")]
        public static void Setup()
        {
            PlayerSettings.companyName = "LightWars";
            PlayerSettings.productName = "Light Wars AR";
            PlayerSettings.SetApplicationIdentifier(
                BuildTargetGroup.Android,
                "com.lightwars.ar");
            PlayerSettings.defaultInterfaceOrientation =
                UIOrientation.Portrait;
            PlayerSettings.Android.minSdkVersion =
                AndroidSdkVersions.AndroidApiLevel24;
            PlayerSettings.Android.targetSdkVersion =
                AndroidSdkVersions.AndroidApiLevel35;
            PlayerSettings.Android.targetArchitectures =
                AndroidArchitecture.ARM64;
            PlayerSettings.vSyncCount = 0;
            PlayerSettings.runInBackground = true;

            var scene = EditorSceneManager.NewScene(
                NewSceneSetup.EmptyScene,
                NewSceneMode.Single);

            var arSessionObject = new GameObject("AR Session");
            arSessionObject.AddComponent<ARSession>();

            var cameraObject = new GameObject("AR Camera");
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.02f, 0.08f, 0.12f);
            camera.nearClipPlane = 0.01f;
            camera.farClipPlane = 30f;
            cameraObject.AddComponent<ARCameraManager>();
            cameraObject.AddComponent<ARCameraBackground>();

            var arManager = arSessionObject.AddComponent<ARRaycastManager>();

            EditorSceneManager.SaveScene(
                scene,
                "Assets/Scenes/LightWarsAR.unity");
            EditorBuildSettings.scenes =
                new[]
                {
                    new EditorBuildSettingsScene(
                        "Assets/Scenes/LightWarsAR.unity",
                        true)
                };

            var logo = AssetDatabase.LoadAssetAtPath<Texture2D>(
                "Assets/Textures/LightWarsLogo.png");
            if (logo != null)
            {
                PlayerSettings.SetIcons(
                    BuildTargetGroup.Android,
                    new[]
                    {
                        logo
                    },
                    IconKind.Application);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Light Wars project setup completed.");
        }
    }
}
