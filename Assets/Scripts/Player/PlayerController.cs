using UnityEngine;

namespace GrowUnity.Scripts.Player
{
    public class PlayerController : MonoBehaviour
    {
        #region Serialized Fields
        
        [Header("References")]
        [SerializeField] private PlayerInput _playerInput;
        [SerializeField] private PlayerMovement _playerMovement;
        [SerializeField] private PlayerJump _playerJump;
        
        #endregion
        
        #region Private Fields
        
        private bool _initialized = false;
        
        #endregion
        
        #region Unity Lifecycle
        
        private void Awake()
        {
            InitializeComponents();
        }
        
        private void OnEnable()
        {
            if (_initialized && _playerInput != null)
            {
                SubscribeToInput();
            }
        }
        
        private void OnDisable()
        {
            if (_initialized && _playerInput != null)
            {
                UnsubscribeFromInput();
            }
        }
        
        #endregion
        
        #region Private Methods
        
        private void InitializeComponents()
        {
            _playerInput = GetComponent<PlayerInput>();
            _playerMovement = GetComponent<PlayerMovement>();
            _playerJump = GetComponent<PlayerJump>();
            
            bool missingComponents = false;
            
            if (_playerInput == null)
            {
                Debug.LogError("PlayerController: PlayerInput component not found!");
                missingComponents = true;
            }
            
            if (_playerMovement == null)
            {
                Debug.LogError("PlayerController: PlayerMovement component not found!");
                missingComponents = true;
            }
            
            if (_playerJump == null)
            {
                Debug.LogError("PlayerController: PlayerJump component not found!");
                missingComponents = true;
            }
            
            if (missingComponents)
            {
                enabled = false;
                return;
            }
            
            SubscribeToInput();
            _initialized = true;
        }
        
        private void SubscribeToInput()
        {
            _playerInput.OnMove += HandleMoveInput;
            _playerInput.OnJump += HandleJumpInput;
        }
        
        private void UnsubscribeFromInput()
        {
            _playerInput.OnMove -= HandleMoveInput;
            _playerInput.OnJump -= HandleJumpInput;
        }
        
        private void HandleMoveInput(float horizontalInput)
        {
            _playerMovement.Move(horizontalInput);
        }
        
        private void HandleJumpInput()
        {
            _playerJump.Jump();
        }
        
        #endregion
    }
}
