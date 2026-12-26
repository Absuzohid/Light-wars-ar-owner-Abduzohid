using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace LightWars.Core
{
    public sealed class GameBootstrap : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Initialize()
        {
            if (Object.FindObjectOfType<GameBootstrap>() != null)
            {
                return;
            }

            var root = new GameObject("LightWarsBootstrap");
            root.AddComponent<GameBootstrap>();
        }

        private MatchController match;
        private ARSession arSession;
        private Camera arCamera;

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            EnsureEventSystem();
            match = gameObject.AddComponent<MatchController>();
            CreateARCamera();
        }

        private void EnsureEventSystem()
        {
            if (Object.FindObjectOfType<EventSystem>() != null)
            {
                return;
            }

            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }

        private void CreateARCamera()
        {
            var cameraObject = GameObject.Find("AR Camera");
            if (cameraObject == null)
            {
                cameraObject = new GameObject("AR Camera");
                arCamera = cameraObject.AddComponent<Camera>();
                arCamera.clearFlags = CameraClearFlags.SolidColor;
                arCamera.backgroundColor = new Color(0.02f, 0.08f, 0.12f);
                arCamera.nearClipPlane = 0.01f;
                arCamera.farClipPlane = 30f;
                cameraObject.tag = "MainCamera";
            }
            else
            {
                arCamera = cameraObject.GetComponent<Camera>();
            }

            if (cameraObject.GetComponent<ARCameraManager>() == null)
            {
                cameraObject.AddComponent<ARCameraManager>();
            }

            if (cameraObject.GetComponent<ARCameraBackground>() == null)
            {
                cameraObject.AddComponent<ARCameraBackground>();
            }

            arSession = Object.FindObjectOfType<ARSession>();
            if (arSession == null)
            {
                arSession = new GameObject("AR Session").AddComponent<ARSession>();
            }
        }

        public MatchController Match => match;
    }
}
