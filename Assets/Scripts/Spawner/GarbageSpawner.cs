using System.Collections.Generic;
using Item.Garbage;
using Manager;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Spawner
{
    public class GarbageSpawner : MonoBehaviour
    {
        [Header("Spawn Settings")]
        [SerializeField] private List<GarbageBase> garbagePrefabs;
        [SerializeField] private LayerMask groundMask;
        [SerializeField] private float radius;
        [SerializeField] private float maxHeight;
        [SerializeField] private float rayStartHeight;

        private readonly List<GarbageBase> _spawnedGarbageCache = new();
        private const float SpawnPositionAdjustValue = 0.5f;

        private void Start()
        {
            SpawnGarbage();
        }
        
        private void OnEnable()
        {
            _spawnedGarbageCache.Clear();
        }

        private void OnDisable()
        {
            _spawnedGarbageCache.Clear();
        }

        private void SpawnGarbage()
        {
            if (garbagePrefabs.Count <= 0) return;

            var spawnBounds = new Bounds(
                transform.position + Vector3.up * (maxHeight * 0.5f),
                new Vector3(radius * 2f, maxHeight, radius * 2f)
            );

            foreach (var t in garbagePrefabs)
            {
                var offset = Random.insideUnitSphere * radius;
                var origin = transform.position + new Vector3(offset.x, 0f, offset.y);
                origin.y = rayStartHeight;

                if (Physics.Raycast(origin, Vector3.down, out var hit, rayStartHeight + 2f, groundMask)
                    && hit.point.y <= maxHeight)
                {
                    var upPosition = new Vector3(hit.point.x, hit.point.y + SpawnPositionAdjustValue, hit.point.z);
                    var spawned = Instantiate(t, upPosition, Quaternion.identity);
                    spawned.transform.SetParent(transform);
                    spawned.transform.localScale = Vector3.one * 2f;
                    spawned.owner = this;

                    Physics.SyncTransforms();

                    if (!spawnBounds.Contains(spawned.transform.position))
                    {
                        Debug.LogWarning($"[GarbageSpawner] Out of bounds on spawn: {spawned.name} at {spawned.transform.position}", spawned);
                        Destroy(spawned.gameObject);
                        continue;
                    }

                    _spawnedGarbageCache.Add(spawned);
                }
            }

            GameManager.Instance.Register(_spawnedGarbageCache);
        }

        public void HandleGarbageOutOfBounds(GarbageBase garbage)
        {
            if (garbage == null) return;

            _spawnedGarbageCache.Remove(garbage);

            if (GameManager.Instance != null)
            {
                GameManager.Instance.UnRegister(garbage);
            }
            else
            {
                garbage.CompleteRemove();
            }
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            var cubeCenter = transform.position + Vector3.up * (maxHeight * 0.5f);
            Gizmos.DrawWireCube(cubeCenter, new Vector3(radius * 2f, maxHeight, radius * 2f));
            
            Gizmos.color = Color.green;
            var startPos = transform.position + Vector3.up * rayStartHeight;
            Gizmos.DrawRay(startPos, Vector3.down * (rayStartHeight + 2f));
        }
#endif
    }
}