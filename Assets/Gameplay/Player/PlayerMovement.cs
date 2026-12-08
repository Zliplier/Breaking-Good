using Gameplay.Scene;
using InputSO;
using UnityEngine;
using UnityEngine.InputSystem;
using Zlipacket.Core.Tools.Utilities;

namespace Gameplay.Player
{
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Configs")]
        public float walkSpeed = 7;
        public float groundAccel = 10;
        public float groundDecel = 20;
        public float airAccel;
        public float airDecel;
        public Vector3 gravity;
        public float gravityAccel;
        
        [Range(0, 1)]
        public float turnCompensation = 0.9f;
        
        public LayerMask groundLayer;
        public Vector3 groundBoxSize;
        public float groundRayDistance;
        
        [Header("Input")]
        [field: SerializeField] public PlayerMapContext playerInputMap { get; private set; }

        [Header("Components")]
        [SerializeField] private Rigidbody rb;
        [SerializeField] private Transform feetPos;
        
        [Header("Enable")]
        public bool moveEnabled = true;
        public bool gravityEnabled = true;
        
        public bool IsGrounded { get; private set; } = true;
        public bool IsFacingRight { get; private set; } = true;
        
        public Vector3 ForwardVector => IsFacingRight ? Vector3.right : Vector3.left;
        
        public float acceleration => IsGrounded? groundAccel : airAccel;
        public float deceleration => IsGrounded? groundDecel : airDecel;
        public Vector3 movementInput { get; private set; } = Vector3.zero;
        
        //Velocity
        private Vector3 velocity => moveVelocity + gravityVelocity + additionalVelocity;
        private Vector3 moveVelocity;
        private Vector3 gravityVelocity = Vector3.zero;
        private Vector3 additionalVelocity = Vector3.zero;
        
        private void OnEnable()
        {
            playerInputMap.OnMove += MovementInput;
        }

        private void OnDisable()
        {
            playerInputMap.OnMove -= MovementInput;
        }

        private void MovementInput(InputAction.CallbackContext context)
        {
            if (PauseManager.Instance.IsPaused || HeistScene.Instance.IsPlayerWin || HeistScene.Instance.IsGameOver)
                return;
            
            Vector2 input = context.ReadValue<Vector2>();
            movementInput = input != Vector2.zero ? new Vector3(input.x, 0f, 0f).normalized : Vector3.zero;
        }
        
        private void Update()
        {
            //UpdateTimer(Time.deltaTime);
            TurnCheck();
        }
        
        private void FixedUpdate()
        {
            CollisionCheck();
            DebugGroundCheck();
            
            if (gravityEnabled)
                HandleGravity();
            
            HandleHorizontal();
	        
            
            
            //HandleImpulse();
	        
            ApplyMovement();
        }

        private void TurnCheck()
        {
            if (moveVelocity.x > 0)
                IsFacingRight = true;
            else if (moveVelocity.x < 0)
                IsFacingRight = false;
	        
            // Turn Left
            if (moveVelocity.x > 0 && movementInput.x < 0)
            {
                moveVelocity.x -= moveVelocity.x * turnCompensation;
            }
            // Turn Right
            else if (moveVelocity.x < 0 && movementInput.x > 0)
            {
                moveVelocity.x -= moveVelocity.x * turnCompensation;
            }

            /*if ((moveVelocity.z < 0 && movementInput.z > 0) || (moveVelocity.z < 0 && movementInput.z > 0))
            {
                moveVelocity.z -= moveVelocity.z * turnCompensation;
            }*/
        }

        private void ApplyMovement()
        {
            rb.linearVelocity = velocity;
            //rb.MovePosition(rb.position + (velocity * Time.fixedDeltaTime));
        }
        
        private void HandleHorizontal()
        {
            float targetSpeed;
            float accelRate;

            if (movementInput.sqrMagnitude > 0f && moveEnabled)
            {
                targetSpeed = walkSpeed;
                accelRate = acceleration;
            }
            else
            {
                targetSpeed = 0f;
                accelRate = deceleration;
            }
            
            moveVelocity = Vector3.Lerp(
                moveVelocity, 
                movementInput * targetSpeed, 
                accelRate * Time.fixedDeltaTime);
        }
        
        private void HandleGravity()
        {
            if (IsGrounded)
                gravityVelocity = Vector3.zero;
            else
                gravityVelocity = Vector3.Lerp(gravityVelocity, gravity, gravityAccel * Time.fixedDeltaTime);
        }
        
        private void CollisionCheck()
        {
            GroundCheck();
        }

        private void GroundCheck()
        {
            Vector3 boxSize = groundBoxSize;
            Vector3 boxOrigin = feetPos.position;

            bool hit = Physics.BoxCast(boxOrigin, boxSize / 2, Vector3.down, out var groundHit, Quaternion.identity,
                groundRayDistance, groundLayer);
            if (hit)
            {
                if (!IsGrounded)
                {
                    IsGrounded = true;
                    OnLanding();
                }
            }
            else
            {
                if (IsGrounded)
                {
                    IsGrounded = false;
                    TakeOff();
                }
            }
        }

        private void OnLanding()
        {
            //Debug.Log("OnLanding");
            /*CancelJump();
            
            jumpUsed = 0;
            jumpCoyoteTime = 0f;*/
            
            gravityVelocity = Vector3.zero;
        }

        private void TakeOff()
        {
            //Debug.Log("TakeOff");
            //jumpCoyoteTime = jumpCoyote;
        }
        
        private void DebugGroundCheck()
        {
            Vector3 boxSize = groundBoxSize;
            Vector3 boxOrigin = feetPos.position;
            Color color = IsGrounded ? Color.green : Color.red;
            
            ExtDebug.DrawBoxCastBox(boxOrigin, boxSize / 2, Quaternion.identity, Vector3.down, groundRayDistance, color);
        }
    }
}