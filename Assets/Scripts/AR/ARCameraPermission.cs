using UnityEngine;

namespace LightWars.AR
{
    public sealed class ARCameraPermission : MonoBehaviour
    {
        public bool IsCameraAuthorized
        {
            get
            {
#if UNITY_ANDROID
                return UnityEngine.Android.Permission.HasUserAuthorizedPermission(
                    UnityEngine.Android.Permission.Camera);
#else
                return Application.HasUserAuthorization(UserAuthorization.WebCam);
#endif
            }
        }

        public void RequestCameraPermission(System.Action<bool> callback)
        {
#if UNITY_ANDROID
            if (IsCameraAuthorized)
            {
                callback?.Invoke(true);
                return;
            }

            var callbacks = new UnityEngine.Android.PermissionCallbacks();
            callbacks.PermissionGranted += _ => callback?.Invoke(true);
            callbacks.PermissionDenied += _ => callback?.Invoke(false);
            callbacks.PermissionDeniedAndDontAskAgain += _ => callback?.Invoke(false);
            UnityEngine.Android.Permission.RequestUserPermission(
                UnityEngine.Android.Permission.Camera,
                callbacks);
#else
            var operation = Application.RequestUserAuthorization(UserAuthorization.WebCam);
            StartCoroutine(WaitForPermission(operation, callback));
#endif
        }

#if !UNITY_ANDROID
        private System.Collections.IEnumerator WaitForPermission(
            AsyncOperation operation,
            System.Action<bool> callback)
        {
            yield return operation;
            callback?.Invoke(Application.HasUserAuthorization(UserAuthorization.WebCam));
        }
#endif
    }
}
