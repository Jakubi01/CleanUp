using Item.Garbage;
using Manager;
using UnityEngine;

namespace Spawner
{
    public class KillZone : MonoBehaviour
    {
        private GarbageSpawner _spawner;
        
        private void Awake()
        {
            var c = GetComponent<BoxCollider>();
            c.isTrigger = true;
        }

        private void Start()
        {
            _spawner = FindAnyObjectByType<GarbageSpawner>();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.TryGetComponent(out GarbageBase g)) return;
            
            _spawner.HandleGarbageOutOfBounds(g);
        }
    }
}