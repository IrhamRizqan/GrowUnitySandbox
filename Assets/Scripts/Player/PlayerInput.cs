using UnityEngine;
using UnityEngine.InputSystem;

namespace GrowUnity.Scripts.Player
{
    public class PlayerInput : MonoBehaviour
    {
        #region Serialized Fields
        
        [Header("Input Actions")]
        [Tooltip("Assign the PlayerInputActions.asset created in Unity Editor")]
        [SerializeField] private InputActionAsset _inputActionAsset;
        
        #endregion
        
        #region Private Fields
        
        private InputAction _moveAction;
        private InputAction _jumpAction;
        private InputActionMap _playerActionMap;
        
        #endregion
        
        #region Public Events
        
        public event System.Action<float> OnMove;
        public event System.Action OnJump;
        
        #endregion
        
        #region Unity Lifecycle
        
        private void Awake()
        {
            if (_inputActionAsset == null)
            {
                Debug.LogError("PlayerInput: InputActionAsset not assigned in Inspector!");
                enabled = false;
                return;
            }
            
            _playerActionMap = _inputActionAsset.FindActionMap("Player", true);
            _moveAction = _inputActionAsset.FindAction("Player/Move", true);
            _jumpAction = _inputActionAsset.FindAction("Player/Jump", true);
        }
        
        private void OnEnable()
        {
            if (_playerActionMap == null) return;
            
            _playerActionMap.Enable();
            
            _moveAction.performed += HandleMove;
            _moveAction.canceled += HandleMoveCanceled;
            _jumpAction.performed += HandleJump;
        }
        
        private void OnDisable()
        {
            if (_playerActionMap == null) return;
            
            _playerActionMap.Disable();
            
            _moveAction.performed -= HandleMove;
            _moveAction.canceled -= HandleMoveCanceled;
            _jumpAction.performed -= HandleJump;
        }
        
        #endregion
        
        #region Input Handlers
        
        private void HandleMove(InputAction.CallbackContext context)
        {
            Vector2 moveValue = context.ReadValue<Vector2>();
            OnMove?.Invoke(moveValue.x);
        }
        
        private void HandleMoveCanceled(InputAction.CallbackContext context)
        {
            OnMove?.Invoke(0f);
        }
        
        private void HandleJump(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                OnJump?.Invoke();
            }
        }
        
        #endregion
    }
}
