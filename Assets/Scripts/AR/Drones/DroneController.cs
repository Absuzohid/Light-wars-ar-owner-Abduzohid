using UnityEngine;

namespace LightWars.AR.Drones
{
    [RequireComponent(typeof(SphereCollider))]
    public sealed class DroneController : MonoBehaviour
    {
        [SerializeField] private float speed = 0.32f;
        [SerializeField] private int health = 100;

        public int Health => health;
        public bool IsDestroyed => health <= 0;

        private Vector3 center;
        private Vector3 axis;
        private float offset;
        private float radius;

        public void Configure(Vector3 anchor, float phase, float patrolRadius)
        {
            center = anchor;
            offset = phase;
            radius = Mathf.Clamp(patrolRadius, 0.25f, 1.5f);
            axis = Random.insideUnitSphere.normalized;
            if (axis.y > 0.75f)
            {
                axis.y = 0.3f;
            }

            transform.position = anchor + AxisPosition(Time.time);
        }

        private Vector3 AxisPosition(float time)
        {
            var angle = time * speed + offset;
            return new Vector3(
                Mathf.Sin(angle) * radius,
                0.55f + Mathf.Sin(angle * 1.7f) * 0.18f,
                Mathf.Cos(angle) * radius);
        }

        private void Update()
        {
            if (IsDestroyed)
            {
                return;
            }

            transform.position = center + AxisPosition(Time.time);
            transform.Rotate(Vector3.up, 110f * Time.deltaTime, Space.World);
        }

        public bool ApplyDamage(int damage)
        {
            if (IsDestroyed)
            {
                return false;
            }

            health = Mathf.Max(0, health - Mathf.Max(1, damage));
            if (IsDestroyed)
            {
                Explode();
            }

            return IsDestroyed;
        }

        private void Explode()
        {
            var burst = new GameObject("DroneBurst");
            burst.transform.position = transform.position;
            var light = burst.AddComponent<Light>();
            light.color = new Color(0.2f, 0.75f, 1f);
            light.range = 2f;
            light.intensity = 5f;
            Destroy(burst, 0.18f);
            Destroy(gameObject, 0.05f);
        }
    }
}
