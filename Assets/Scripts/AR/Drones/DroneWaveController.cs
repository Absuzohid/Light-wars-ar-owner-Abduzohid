using System.Collections.Generic;
using UnityEngine;

namespace LightWars.AR.Drones
{
    public sealed class DroneWaveController : MonoBehaviour
    {
        [SerializeField] private int firstWaveCount = 6;
        [SerializeField] private int maxWaves = 3;
        [SerializeField] private float spawnRadius = 1.1f;

        private readonly List<GameObject> activeDrones = new List<GameObject>();
        private int waveIndex;
        private Vector3 spawnAnchor;

        public int WaveIndex => waveIndex;
        public int AliveDroneCount => activeDrones.Count;

        public void Configure(Vector3 anchor)
        {
            spawnAnchor = anchor;
            waveIndex = 1;
            SpawnWave();
        }

        public void SpawnWave()
        {
            ClearDestroyed();
            if (waveIndex > maxWaves)
            {
                return;
            }

            var count = firstWaveCount + (waveIndex - 1) * 2;
            for (var i = 0; i < count; i++)
            {
                var angle = i * Mathf.PI * 2f / count;
                var position = spawnAnchor + new Vector3(
                    Mathf.Cos(angle) * spawnRadius,
                    0.6f,
                    Mathf.Sin(angle) * spawnRadius);
                activeDrones.Add(DroneFactory.Create(position, i * 0.55f));
            }
        }

        private void Update()
        {
            ClearDestroyed();
        }

        private void ClearDestroyed()
        {
            for (var i = activeDrones.Count - 1; i >= 0; i--)
            {
                if (activeDrones[i] == null)
                {
                    activeDrones.RemoveAt(i);
                }
            }

            if (activeDrones.Count == 0 && waveIndex > 0 && waveIndex <= maxWaves)
            {
                waveIndex++;
                Invoke(nameof(SpawnWave), 1.2f);
            }
        }
    }
}
