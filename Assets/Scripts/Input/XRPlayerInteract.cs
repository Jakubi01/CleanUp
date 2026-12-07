using Assets.Scripts.Interface;
using Interface;
using Item;
using Manager;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Input
{
    /**
     * RightHand -> Item Get
     * if input => action input => held item action
     */
    
    public class XRPlayerInteract : MonoBehaviour, IVrInitializable
    {
        [SerializeField] private Transform rightHandSocket;
        [SerializeField] private Transform eyeTransform;
        [SerializeField] private LayerMask itemLayerMask;
        [SerializeField] private string rightHandControllerName;
        [SerializeField] private string rightHandName;
        
        /**
         * if true use XROrigin right hand socket
         */
        [SerializeField] private bool useSimRightHandSocket = true;

        private XRPlayerInput _input;
        private XRPlayerAction _action;
        
        private Transform _rightHandControllerTransform;
        
        private IInteractable  _currentWatchingItem;
        private IInteractable  _lastWatchingItem;

        private bool _hasItem;

        public ItemBase CurrentInteractable { get; private set; }

        private void Awake()
        {
            _input = GetComponent<XRPlayerInput>();
            _action = GetComponent<XRPlayerAction>();
        }

        private void Start()
        {
            CheckRightHandTransform();
        }
        
        private void Update()
        {
            CheckRightHandTransform();
            FocusInteractable();
            TryInteract();
            TryDropItem();
        }

        private void FocusInteractable()
        {
            if (eyeTransform is null) return;
    
            if (!Physics.Raycast(eyeTransform.position, eyeTransform.forward, out var hit, 5f, itemLayerMask))
            {
                ClearCurrentItem();
                return;
            }

            if (!hit.collider.TryGetComponent<IInteractable>(out var interactable))
            {
                ClearCurrentItem();
                return;
            }

            if (_lastWatchingItem == interactable) return;
    
            _input?.ConsumeInteract();

            ClearCurrentItem();
            _currentWatchingItem = interactable;
            _lastWatchingItem = interactable;

            _currentWatchingItem.ShowDescription();
        }

        private void TryInteract()
        {
            if (_input is null || _currentWatchingItem == null) return;
    
            var interactPressed = _input.ConsumeInteract();
            if (!interactPressed) return;

            _currentWatchingItem.Interact(this);
        }

        private void ClearCurrentItem()
        {
            switch (_lastWatchingItem)
            {
                case null:
                    return;
                case Object obj when obj:
                case not null:
                    _lastWatchingItem.HideDescription();
                    break;
            }

            _lastWatchingItem = null;
            _currentWatchingItem = null;
        }

        public bool CanCollect(ItemBase itemBase)
        {
            if(itemBase is null) return false;
            return !_hasItem;
        }

        public void CollectItem(ItemBase itemBase)
        {
            if (_hasItem || itemBase is null) return;
            
            itemBase.gameObject.transform.SetParent(rightHandSocket);
            itemBase.gameObject.transform.localPosition = Vector3.zero;
            itemBase.gameObject.transform.localRotation = Quaternion.identity;
            
            if (itemBase.TryGetComponent<Rigidbody>(out var rb)) rb.isKinematic = true;
            if (itemBase.TryGetComponent<Collider>(out var col)) col.enabled = false;
            
            CurrentInteractable = itemBase;
            CurrentInteractable.IsHeld = true;
            itemBase.SetHolder(this);
            _hasItem = true;
            _action.SetItem(itemBase);
            SoundManager.Instance?.PlaySfx(SfxPlayType.GetItem);
        }

        internal void OnHeldItemDestroyed(ItemBase itemBase)
        {
            if (ReferenceEquals(_currentWatchingItem, itemBase))
                _currentWatchingItem = null;
            if (ReferenceEquals(_lastWatchingItem, itemBase))
                _lastWatchingItem = null;

            if (!ReferenceEquals(CurrentInteractable, itemBase)) return;

            CurrentInteractable = null;
            _hasItem = false;
            _action?.ClearItem(itemBase);
        }

        private void TryDropItem()
        {
            if (_input is null) return;

            var pressed = _input.ConsumeDrop();
            if (!pressed) return;

            DropItem();
        }
        
        private void DropItem()
        {
            if (!_hasItem || CurrentInteractable is null) return;
            
            CurrentInteractable.gameObject.transform.SetParent(null);

            if (CurrentInteractable.TryGetComponent<Rigidbody>(out var rb))
            {
                rb.isKinematic = false;
                rb.AddForce(eyeTransform.forward * 2f, ForceMode.Impulse);
            }

            if (CurrentInteractable.TryGetComponent<Collider>(out var col)) col.enabled = true;

            var droppedItem = CurrentInteractable;
            CurrentInteractable.IsHeld = false;
            CurrentInteractable.SetHolder(null);
            CurrentInteractable = null;
            _hasItem = false;
            _action?.ClearItem(droppedItem);
            SoundManager.Instance?.PlaySfx(SfxPlayType.ThrowItem);
        }

        private void CheckRightHandTransform()
        {
            if (useSimRightHandSocket) return;
            
            if (_rightHandControllerTransform is null)
            {
                FindRightHandAutomatically();
            }

            if (_rightHandControllerTransform is not null && rightHandSocket is not null)
            {
                rightHandSocket.position = _rightHandControllerTransform.position;
                rightHandSocket.rotation = _rightHandControllerTransform.rotation;
            }
        }
        
        private void FindRightHandAutomatically()
        {
            if (_rightHandControllerTransform is not null) return;
            
            var target = FindInChildren(transform.parent, rightHandControllerName) ?? FindInChildren(transform.parent, rightHandName);
            if (target is not null)
            {
                _rightHandControllerTransform = target.transform;
            }
        }
        
        private GameObject FindInChildren(Transform parent, string targetName)
        {
            if (parent is null || string.IsNullOrEmpty(name)) return null;

            foreach (Transform child in parent)
            {
                if (!child.TryGetComponent<Transform>(out _)) continue;
                if (child.name == targetName)
                    return child.gameObject;
            }
            return null;
        }

        public void InitializeAfterAttach()
        {
            rightHandSocket = transform.Find("RightHandSocket");
            eyeTransform = transform.Find("MainCamera");
            itemLayerMask = LayerMask.NameToLayer("Item");
        }
    }
}