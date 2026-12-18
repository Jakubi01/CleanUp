using Item.Tools;
using Manager;
using Spawner;
using UnityEngine;

namespace Item.Garbage
{
    public class GarbageBase : ItemBase
    {
        public GarbageType type;
        public ToolType requiredToolType = ToolType.None;
        public int scoreValue = 10;
        public GarbageSpawner owner;

        private bool _destroyed;

        protected override void Awake()
        {
            base.Awake();
            OnAction += ActionCall;
        }

        private void FixedUpdate()
        {
            if (_destroyed) return;

            if (transform.position.y <= -100f)
            {
                _destroyed = true;
                owner?.HandleGarbageOutOfBounds(this);
            }
        }

        private void ActionCall()
        {
            GameManager.Instance.UnRegister(this);
        }

        public void CompleteRemove()
        {
            NotifyHolderItemDestroyed();
            Destroy(gameObject);
        }
    }
}
