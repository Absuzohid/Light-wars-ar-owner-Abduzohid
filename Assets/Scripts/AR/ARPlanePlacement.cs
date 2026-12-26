using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace LightWars.AR
{
    [RequireComponent(typeof(ARRaycastManager))]
    public sealed class ARPlanePlacement : MonoBehaviour
    {
        [SerializeField] private GameObject dronePrefab;
        [SerializeField] private int droneCount = 6;

        private ARRaycastManager raycastManager;
        private readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();

        private void Awake()
        {
            raycastManager = GetComponent<ARRaycastManager>();
        }

        public bool TryPlaceAtScreenPoint(Vector2 screenPoint)
        {
            if (!raycastManager.Raycast(screenPoint, hits, TrackableType.PlaneWithinPolygon))
            {
                return false;
            }

            var pose = hits[0].pose;
            PlaceDrones(pose.position);
            return true;
        }

        public void PlaceDrones(Vector3 anchor)
        {
            for (var i = 0; i < droneCount; i++)
            {
                if (dronePrefab == null)
                {
                    Drones.DroneFactory.Create(anchor + Random.insideUnitSphere * 0.8f, i * 0.7f);
                }
                else
                {
                    var drone = Instantiate(dronePrefab, anchor, Quaternion.identity);
                    drone.GetComponent<Drones.DroneController>()?.Configure(anchor, i * 0.7f, 0.8f);
                }
            }
        }
    }
}
