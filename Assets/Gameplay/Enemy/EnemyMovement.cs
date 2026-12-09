using Gameplay.Enemy.Patrol;
using UnityEngine;

namespace Gameplay.Enemy
{
    public class EnemyMovement : MonoBehaviour
    {
        [Header("Configs")]
        public float moveSpeed = 5;
        public float stoppingDistance = 0.1f;
        
        [Header("Components")]
        [SerializeField] private EnemyController controller;
        [SerializeField] private Rigidbody rb;
        
        public bool IsFacingRight = true;
        
        public Vector3 ForwardVector => IsFacingRight ? Vector3.right : Vector3.left;
        public Vector3 movementInput { get; private set; } = Vector3.zero;
        
        private Vector3 velocity => moveVelocity;
        private Vector3 moveVelocity;
        
        private PatrolNode destination;

        private void Update()
        {
            TurnCheck();
            MovementInput();
        }

        private void FixedUpdate()
        {
            HandleHorizontal();
            ApplyMovement();
        }
        
        private void MovementInput()
        {
            if (destination == null)
            {
                movementInput = Vector3.zero;
                return;
            }

            float rawDistance = controller.pawn.transform.position.x - destination.transform.position.x;
            movementInput = rawDistance < 0f ? Vector3.right : -Vector3.right;
            
            if (Mathf.Abs(rawDistance) <= stoppingDistance)
            {
                movementInput = Vector3.zero;
                DestinationReached();
            }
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
                moveVelocity.x -= moveVelocity.x;
            }
            // Turn Right
            else if (moveVelocity.x < 0 && movementInput.x > 0)
            {
                moveVelocity.x -= moveVelocity.x;
            }
        }
        
        private void HandleHorizontal()
        {
            float targetSpeed;

            if (movementInput.sqrMagnitude > 0f)
            {
                targetSpeed = moveSpeed;
            }
            else
            {
                targetSpeed = 0f;
            }
            
            moveVelocity = movementInput * targetSpeed;
        }
        
        private void ApplyMovement()
        {
            rb.linearVelocity = velocity;
        }

        public void SetDestination(PatrolNode destination)
        {
            this.destination = destination;
            Debug.Log("Setting Destination: " + destination.name);
        }
        
        private void DestinationReached()
        {
            controller.ExecuteNode(destination);
            destination = null;
        }
    }
}