using InputSO;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Gameplay.Player
{
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Configs")]
        public float walkSpeed = 7;
        public float groundAccel = 10;
        public float groundDecel = 20;
        
        [Range(0, 1)]
        public float turnCompensation = 0.9f;
        
        [Header("Input")]
        [field: SerializeField] public PlayerMapContext playerInputMap { get; private set; }

        [Header("Components")]
        [SerializeField] private Rigidbody rb;
        
        [Header("Enable")]
        public bool moveEnabled = true;
        
        public bool IsFacingRight { get; private set; } = true;
        
        public float acceleration => groundAccel;
        public float deceleration => groundDecel;
        public Vector3 movementInput { get; private set; } = Vector3.zero;
        
        //Velocity
        private Vector3 velocity => moveVelocity + additionalVelocity;
        private Vector3 moveVelocity;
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
            Vector2 input = context.ReadValue<Vector2>();
            movementInput = input != Vector2.zero ? new Vector3(input.x, 0f, input.y).normalized : Vector3.zero;
        }
        
        private void Update()
        {
            //UpdateTimer(Time.deltaTime);
            TurnCheck();
        }
        
        private void FixedUpdate()
        {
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

            if ((moveVelocity.z < 0 && movementInput.z > 0) || (moveVelocity.z < 0 && movementInput.z > 0))
            {
                moveVelocity.z -= moveVelocity.z * turnCompensation;
            }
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
    }
}