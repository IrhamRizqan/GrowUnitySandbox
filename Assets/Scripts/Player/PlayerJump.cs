using UnityEngine;

namespace GrowUnity.Scripts.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerJump : MonoBehaviour
    {
        #region Serialized Fields
        
        [Header("Jump Settings")]
        [SerializeField] private float _jumpForce = 7f;
        [SerializeField] private float _groundCheckDistance = 0.1f;
        [SerializeField] private LayerMask _groundLayer;
        
        #endregion
        
        #region Private Fields
        
        private Rigidbody2D _rigidbody;
        private bool _isGrounded;
        private Collider2D _collider;
        
        #endregion
        
        #region Unity Lifecycle
        
        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            _collider = GetComponent<Collider2D>();
            
            if (_rigidbody == null)
            {
                Debug.LogError("PlayerJump: Rigidbody2D component not found!");
            }
            
            if (_collider == null)
            {
                Debug.LogError("PlayerJump: Collider2D component not found!");
            }
        }
        
        private void FixedUpdate()
        {
            CheckGrounded();
        }
        
        #endregion
        
        #region Public Methods
        
        public void Jump()
        {
            if (_isGrounded)
            {
                ApplyJumpForce();
            }
        }
        
        #endregion
        
        #region Private Methods
        
        private void ApplyJumpForce()
        {
            _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, _jumpForce);
        }
        
        private void CheckGrounded()
        {
            _isGrounded = Physics2D.BoxCast(
                _collider.bounds.center,
                _collider.bounds.size - new Vector3(0.1f, 0, 0),
                0f,
                Vector2.down,
                _groundCheckDistance,
                _groundLayer
            );
        }
        
        #endregion
        
        #region Debug Methods
        
        private void OnDrawGizmosSelected()
        {
            if (_collider == null) return;
            
            Gizmos.color = Color.yellow;
            Vector3 boxCenter = _collider.bounds.center - new Vector3(0, _groundCheckDistance / 2f, 0);
            Vector3 boxSize = _collider.bounds.size - new Vector3(0.1f, 0, 0);
            boxSize.y = _groundCheckDistance;
            
            Gizmos.DrawWireCube(boxCenter, boxSize);
        }
        
        #endregion
    }
}
