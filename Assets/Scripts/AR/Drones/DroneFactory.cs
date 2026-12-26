using UnityEngine;

namespace LightWars.AR.Drones
{
    public static class DroneFactory
    {
        public static GameObject Create(Vector3 position, float phase)
        {
            var drone = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            drone.name = "LightDrone";
            drone.transform.position = position;
            drone.transform.localScale = new Vector3(0.14f, 0.05f, 0.14f);

            var renderer = drone.GetComponent<Renderer>();
            renderer.material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            renderer.material.color = new Color(0.05f, 0.65f, 1f);
            renderer.material.SetFloat("_Smoothness", 0.9f);

            var glow = new GameObject("DroneGlow");
            glow.transform.SetParent(drone.transform, false);
            glow.transform.localPosition = Vector3.zero;
            var light = glow.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(0.1f, 0.8f, 1f);
            light.range = 1.4f;
            light.intensity = 2f;

            var collider = drone.GetComponent<SphereCollider>();
            collider.radius = 1.7f;

            var controller = drone.AddComponent<DroneController>();
            controller.Configure(position, phase, 0.8f);
            return drone;
        }
    }
}
