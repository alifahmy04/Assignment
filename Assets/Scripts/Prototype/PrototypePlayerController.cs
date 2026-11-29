using UnityEngine;
using UnityEngine.InputSystem;

namespace ElementalAnomaly.Prototype
{
    // Resolve movement early so combat and the animation driver can read this frame's pose and velocity.
    [DefaultExecutionOrder(-100)]
    [RequireComponent(typeof(CharacterController))]
    public sealed class PrototypePlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField, Min(0f)] private float moveSpeed = 5f;
        [SerializeField, Min(1f)] private float sprintMultiplier = 1.6f;

        [Header("Airborne")]
        [SerializeField, Min(0f)] private float jumpHeight = 1.2f;
        [SerializeField] private float gravity = -25f;

        private CharacterController characterController;
        private Transform movementCamera;
        private InputAction moveAction;
        private InputAction jumpAction;
        private InputAction sprintAction;
        private float verticalVelocity;
        private PrototypePlayerHealth health;

        public Transform CameraTarget { get; private set; }
        public bool InputLocked { get; private set; }
        public bool IsJumping { get; private set; }
        public void SetInputLocked(bool locked) => InputLocked = locked;

        public void ReturnToGround(Vector3 position)
        {
            characterController.enabled = false;
            transform.position = position;
            verticalVelocity = 0f;
            IsJumping = false;
            characterController.enabled = true;
        }

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
            health = GetComponent<PrototypePlayerHealth>();
            movementCamera = Camera.main != null ? Camera.main.transform : null;

            CameraTarget = transform.Find("Camera Target");
            if (CameraTarget == null)
            {
                var targetObject = new GameObject("Camera Target");
                CameraTarget = targetObject.transform;
                CameraTarget.SetParent(transform, false);
                CameraTarget.localPosition = new Vector3(0f, 1.4f, 0f);
            }

            CreateInputActions();
        }

        private void OnEnable()
        {
            moveAction.Enable();
            jumpAction.Enable();
            sprintAction.Enable();
        }

        private void OnDisable()
        {
            moveAction.Disable();
            jumpAction.Disable();
            sprintAction.Disable();
        }

        private void OnDestroy()
        {
            moveAction.Dispose();
            jumpAction.Dispose();
            sprintAction.Dispose();
        }

        private void Update()
        {
            if (InputLocked)
            {
                // Dialogue locks steering and jumping while gravity still lets an airborne player land.
                UpdateVerticalVelocity(false);
                characterController.Move(Vector3.up * (verticalVelocity * Time.deltaTime));
                if (characterController.isGrounded) IsJumping = false;
                return;
            }
            if (movementCamera == null && Camera.main != null)
            {
                movementCamera = Camera.main.transform;
            }

            Vector2 input = moveAction.ReadValue<Vector2>();
            Vector3 desiredDirection = GetCameraRelativeDirection(input);

            // Face the aim, not movement: A/D strafe and S backpedals.
            FaceAimDirection(movementCamera != null ? movementCamera.forward : transform.forward);

            float speed = moveSpeed * (sprintAction.IsPressed() ? sprintMultiplier : 1f);
            UpdateVerticalVelocity();

            Vector3 velocity = desiredDirection * speed;
            velocity.y = verticalVelocity;
            characterController.Move(velocity * Time.deltaTime);
            if (characterController.isGrounded && verticalVelocity <= 0f) IsJumping = false;
        }

        public void FaceAimDirection(Vector3 direction)
        {
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
        }

        private Vector3 GetCameraRelativeDirection(Vector2 input)
        {
            Vector3 forward = movementCamera != null ? movementCamera.forward : Vector3.forward;
            Vector3 right = movementCamera != null ? movementCamera.right : Vector3.right;

            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();

            return Vector3.ClampMagnitude(forward * input.y + right * input.x, 1f);
        }

        private void UpdateVerticalVelocity(bool allowJump = true)
        {
            if (characterController.isGrounded && verticalVelocity < 0f)
            {
                // A small downward speed keeps the controller in contact with the ground.
                verticalVelocity = -2f;
            }

            if (allowJump && characterController.isGrounded && jumpAction.WasPressedThisFrame())
            {
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
                IsJumping = verticalVelocity > 0f;
            }

            verticalVelocity += gravity * Time.deltaTime;
        }

        private void OnControllerColliderHit(ControllerColliderHit hit)
        {
            if (InputLocked) return;
            hit.collider.GetComponentInParent<PrototypeDummyEnemy>()?.TryDamagePlayer(health);
        }

        private void CreateInputActions()
        {
            moveAction = new InputAction("Move", InputActionType.Value);
            moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");
            moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/upArrow")
                .With("Down", "<Keyboard>/downArrow")
                .With("Left", "<Keyboard>/leftArrow")
                .With("Right", "<Keyboard>/rightArrow");
            moveAction.AddBinding("<Gamepad>/leftStick");

            jumpAction = new InputAction("Jump", InputActionType.Button, "<Keyboard>/space");
            jumpAction.AddBinding("<Gamepad>/buttonSouth");

            sprintAction = new InputAction("Sprint", InputActionType.Button, "<Keyboard>/leftShift");
            sprintAction.AddBinding("<Gamepad>/leftStickPress");
        }
    }
}
