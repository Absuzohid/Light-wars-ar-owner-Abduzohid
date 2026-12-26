using UnityEngine;
using UnityEngine.XR.ARFoundation;

namespace LightWars.AR
{
    public sealed class ARSessionLifecycle : MonoBehaviour
    {
        [SerializeField] private ARSession arSession;

        private void OnEnable()
        {
            ARSession.stateChanged += OnARSessionStateChanged;
        }

        private void OnDisable()
        {
            ARSession.stateChanged -= OnARSessionStateChanged;
        }

        private void OnARSessionStateChanged(ARSessionStateChangedEventArgs args)
        {
            Debug.Log($"AR session state: {args.state}");
        }

        public void StartSession()
        {
            if (arSession == null)
            {
                Debug.LogError("ARSession reference is not assigned.");
                return;
            }

            arSession.enabled = true;
        }

        public void PauseSession()
        {
            if (arSession != null)
            {
                arSession.enabled = false;
            }
        }
    }
}

