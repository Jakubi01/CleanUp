using System.Collections.Generic;
using Assets.Scripts.Interface;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Input
{
    public class XRPlayerInput : MonoBehaviour, IVrInitializable
    {
        [Header("Input Actions")]
        [SerializeField] private InputActionReference moveAction;
        [SerializeField] private InputActionReference lookAction;
        [SerializeField] private InputActionReference interactAction;
        [SerializeField] private InputActionReference dropAction;
        [SerializeField] private InputActionReference crouchAction;
        [SerializeField] private InputActionReference jumpAction;
        [SerializeField] private InputActionReference sprintAction;
        [SerializeField] private InputActionReference actionAction;

        public Vector2 MoveInput { get; private set; }
        public Vector2 LookInput { get; private set; }

        public bool IsCrouching { get; private set; }
        public bool IsSprinting { get; private set; }

        public bool LookIsMouseDelta { get; private set; }

        private bool _interactPressed;
        private bool _dropPressed;
        private bool _jumpPressed;
        private bool _actionPressed;

        private InputActionAsset _inputActions;
        private bool _isBound;
        private readonly List<InputActionReference> _runtimeReferences = new List<InputActionReference>();

        private void OnEnable()
        {
            BindAll();
        }

        private void OnDisable()
        {
            UnbindAll();
        }

        private void OnDestroy()
        {
            // 런타임에 동적으로 생성한 InputActionReference 메모리 해제
            for (int i = 0; i < _runtimeReferences.Count; i++)
            {
                if (_runtimeReferences[i] != null)
                {
                    Destroy(_runtimeReferences[i]);
                }
            }
            _runtimeReferences.Clear();
        }

        public void InitializeAfterAttach()
        {
            // 혹시 이미 바인딩되어 있다면 먼저 해제
            UnbindAll();

            if (_inputActions == null)
            {
                _inputActions = Resources.Load<InputActionAsset>("InputSystem_Actions");
            }

            if (_inputActions == null)
            {
                Debug.LogError("[XRPlayerInput] Resources 폴더에서 InputSystem_Actions 에셋을 찾을 수 없습니다!");
                return;
            }

            moveAction = CreateReference("Player/Move");
            lookAction = CreateReference("Player/Look");
            interactAction = CreateReference("Player/Interact");
            dropAction = CreateReference("Player/Drop");
            crouchAction = CreateReference("Player/Crouch");
            jumpAction = CreateReference("Player/Jump");
            sprintAction = CreateReference("Player/Sprint");
            actionAction = CreateReference("Player/Action");

            _inputActions.Enable();

            if (isActiveAndEnabled)
            {
                BindAll();
            }
        }

        private InputActionReference CreateReference(string actionPath)
        {
            InputAction action = _inputActions.FindAction(actionPath);
            if (action == null)
            {
                Debug.LogWarning($"[XRPlayerInput] InputAction을 찾지 못했습니다: {actionPath}");
                return null;
            }

            InputActionReference reference = InputActionReference.Create(action);
            _runtimeReferences.Add(reference);
            return reference;
        }

        private void BindAll()
        {
            if (_isBound) return;

            Bind(moveAction, OnMove);
            Bind(lookAction, OnLook);
            Bind(interactAction, OnInteract);
            Bind(dropAction, OnDrop);
            Bind(crouchAction, OnCrouch);
            Bind(jumpAction, OnJump);
            Bind(sprintAction, OnSprint);
            Bind(actionAction, OnAction);

            _isBound = true;
        }

        private void UnbindAll()
        {
            if (!_isBound) return;

            Unbind(moveAction, OnMove);
            Unbind(lookAction, OnLook);
            Unbind(interactAction, OnInteract);
            Unbind(dropAction, OnDrop);
            Unbind(crouchAction, OnCrouch);
            Unbind(jumpAction, OnJump);
            Unbind(sprintAction, OnSprint);
            Unbind(actionAction, OnAction);

            MoveInput = Vector2.zero;
            LookInput = Vector2.zero;

            IsCrouching = false;
            IsSprinting = false;

            _interactPressed = false;
            _dropPressed = false;
            _jumpPressed = false;
            _actionPressed = false;

            _isBound = false;
        }

        private void Bind(InputActionReference reference, System.Action<InputAction.CallbackContext> callback)
        {
            if (reference == null || reference.action == null)
                return;

            var action = reference.action;
            action.performed += callback;
            action.canceled += callback;
            action.Enable();
        }

        private void Unbind(InputActionReference reference, System.Action<InputAction.CallbackContext> callback)
        {
            if (reference == null || reference.action == null)
                return;

            InputAction action = reference.action;
            action.performed -= callback;
            action.canceled -= callback;
            action.Disable();
        }

        public void OnMove(InputAction.CallbackContext ctx)
        {
            MoveInput = ctx.canceled ? Vector2.zero : ctx.ReadValue<Vector2>();
        }

        public void OnLook(InputAction.CallbackContext ctx)
        {
            if (ctx.canceled)
            {
                LookInput = Vector2.zero;
                return;
            }

            LookInput = ctx.ReadValue<Vector2>();
            LookIsMouseDelta = ctx.control != null && ctx.control.device is Mouse;
        }

        public void OnInteract(InputAction.CallbackContext ctx)
        {
            if (ctx.performed) _interactPressed = true;
        }

        public void OnDrop(InputAction.CallbackContext ctx)
        {
            if (ctx.performed) _dropPressed = true;
        }

        public void OnCrouch(InputAction.CallbackContext ctx)
        {
            IsCrouching = !ctx.canceled && ctx.ReadValueAsButton();
        }

        public void OnJump(InputAction.CallbackContext ctx)
        {
            if (ctx.performed) _jumpPressed = true;
        }

        public void OnSprint(InputAction.CallbackContext ctx)
        {
            IsSprinting = !ctx.canceled && ctx.ReadValueAsButton();
        }

        public void OnAction(InputAction.CallbackContext ctx)
        {
            if (ctx.performed) _actionPressed = true;
        }

        public bool ConsumeInteract()
        {
            var pressed = _interactPressed;
            _interactPressed = false;
            return pressed;
        }

        public bool ConsumeDrop()
        {
            var pressed = _dropPressed;
            _dropPressed = false;
            return pressed;
        }

        public bool ConsumeJump()
        {
            var pressed = _jumpPressed;
            _jumpPressed = false;
            return pressed;
        }

        public bool ConsumeAction()
        {
            var pressed = _actionPressed;
            _actionPressed = false;
            return pressed;
        }

        private void LateUpdate()
        {
            if (LookIsMouseDelta)
                LookInput = Vector2.zero;
        }

        internal static void CursorControl(CursorLockMode cursorLockMode, bool visible)
        {
            Cursor.lockState = cursorLockMode;
            Cursor.visible = visible;
        }
    }
}
