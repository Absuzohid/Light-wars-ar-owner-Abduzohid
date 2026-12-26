using LightWars.AR.Drones;
using UnityEngine;

namespace LightWars.AR
{
    public sealed class DroneTargeting : MonoBehaviour
    {
        [SerializeField] private Camera targetCamera;
        [SerializeField] private int damage = 34;
        private LineRenderer laser;

        private void Awake()
        {
            if (targetCamera == null)
            {
                targetCamera = Camera.main;
            }

            var laserObject = new GameObject("LaserTrace");
            laserObject.transform.SetParent(transform);
            laser = laserObject.AddComponent<LineRenderer>();
            laser.positionCount = 2;
            laser.startWidth = 0.015f;
            laser.endWidth = 0.005f;
            laser.material = new Material(Shader.Find("Sprites/Default"));
            laser.startColor = new Color(0.2f, 0.9f, 1f, 1f);
            laser.endColor = new Color(1f, 0.2f, 0.5f, 0.2f);
            laser.enabled = false;
        }

        private void Update()
        {
            if (Input.touchCount <= 0)
            {
                return;
            }

            var touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                TryHit(touch.position);
            }
        }

        public bool TryHit(Vector2 screenPoint)
        {
            if (targetCamera == null)
            {
                return false;
            }

            private void ShowLaser(Vector3 start, Vector3 end)
            {
                if (laser == null)
                {
                    return;
                }

                laser.enabled = true;
                laser.SetPosition(0, start);
                laser.SetPosition(1, end);
                CancelInvoke(nameof(HideLaser));
                Invoke(nameof(HideLaser), 0.08f);
            }

            private void HideLaser()
            {
                if (laser != null)
                {
                    laser.enabled = false;
                }
            }

            var ray = targetCamera.ScreenPointToRay(screenPoint);
            ShowLaser(ray.origin, ray.origin + ray.direction * 12f);
            if (Physics.Raycast(ray, out var hit, 20f))
            {
                var drone = hit.collider.GetComponent<DroneController>();
                if (drone != null)
                {
                    return drone.ApplyDamage(damage);
                }
            }

            return false;
        }
    }
}
