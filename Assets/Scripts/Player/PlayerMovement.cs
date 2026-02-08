using UnityEngine;

namespace GrowUnity.Scripts.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMovement : MonoBehaviour
    {
        #region Serialized Fields
        
        [Header("Movement Settings")]
        [SerializeField] private float _moveSpeed = 5f;
        [SerializeField] private float _moveSmoothTime = 0.1f;
        
        #endregion
        
        #region Private Fields
        
        private Rigidbody2D _rigidbody;
        private Vector2 _currentVelocity;
        private Vector2 _targetVelocity;
        private float _horizontalInput;
        private bool _facingRight = true;
        
        #endregion
        
        #region Unity Lifecycle
        
        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            
            if (_rigidbody == null)
            {
                Debug.LogError("PlayerMovement: Rigidbody2D component not found!");
            }
        }
        
        private void FixedUpdate()
        {
            ApplyMovement();
        }
        
        #endregion
        
        #region Public Methods
        
        public void Move(float horizontalInput)
        {
            _horizontalInput = horizontalInput;
            UpdateFacingDirection();
        }
        
        public void Stop()
        {
            _horizontalInput = 0f;
        }
        
        #endregion
        
        #region Private Methods
        
        private void ApplyMovement()
        {
            _targetVelocity = new Vector2(_horizontalInput * _moveSpeed, _rigidbody.linearVelocity.y);
            
            _currentVelocity = Vector2.Lerp(
                _currentVelocity,
                _targetVelocity,
                _moveSmoothTime
            );
            
            _rigidbody.linearVelocity = _currentVelocity;
        }
        
        private void UpdateFacingDirection()
        {
            if (_horizontalInput > 0.1f && !_facingRight)
            {
                Flip();
            }
            else if (_horizontalInput < -0.1f && _facingRight)
            {
                Flip();
            }
        }
        
        private void Flip()
        {
            _facingRight = !_facingRight;
            Vector3 theScale = transform.localScale;
            theScale.x *= -1;
            transform.localScale = theScale;
        }
        
        #endregion
    }
}
