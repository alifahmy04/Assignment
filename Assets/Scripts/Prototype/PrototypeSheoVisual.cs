using UnityEngine;

namespace ElementalAnomaly.Prototype
{
    [RequireComponent(typeof(CharacterController), typeof(PrototypePlayerController))]
    public sealed class PrototypeSheoVisual : MonoBehaviour
    {
        [SerializeField] private Animator animator;

        private static readonly int IsWalking = Animator.StringToHash("IsWalking");
        private static readonly int MoveRight = Animator.StringToHash("MoveRight");
        private static readonly int MoveForward = Animator.StringToHash("MoveForward");
        private static readonly int IsJumping = Animator.StringToHash("IsJumping");
        private static readonly int WalkRate = Animator.StringToHash("WalkRate");
        private static readonly int MeleeSwing = Animator.StringToHash("Melee.Swing");
        private const float MeleeBlendIn = .15f;
        private const float MeleeBlendOut = .22f;
        private const float DirectionDamping = .17f;
        internal const float MeleeDuration = .92f;
        internal const float MeleeContactTime = .56f;
        private CharacterController movement;
        private PrototypePlayerController player;
        private int meleeLayer;
        private float meleeTime = MeleeDuration;
        private float meleeWeight;

        private void Awake()
        {
            movement = GetComponent<CharacterController>();
            player = GetComponent<PrototypePlayerController>();
            meleeLayer = animator.GetLayerIndex("Melee");
        }

        internal bool PlayMeleeSwing()
        {
            if (meleeLayer < 0) return false;
            meleeTime = 0f;
            animator.Play(MeleeSwing, meleeLayer, 0f);
            return true;
        }

        internal void CancelMeleeSwing() => meleeTime = MeleeDuration;

        private void Update()
        {
            // Drive the pose from resolved movement so pushing a wall does not keep the walk cycle going.
            Vector3 velocity = movement.velocity;
            velocity.y = 0f;
            float speed = velocity.magnitude;
            bool walking = !player.InputLocked && movement.isGrounded && speed > .15f;
            animator.SetBool(IsWalking, walking);
            animator.SetBool(IsJumping, !player.InputLocked && player.IsJumping);
            Vector3 direction = walking ? transform.InverseTransformDirection(velocity / speed) : Vector3.zero;
            animator.SetFloat(MoveRight, direction.x, DirectionDamping, Time.deltaTime);
            animator.SetFloat(MoveForward, direction.z, DirectionDamping, Time.deltaTime);
            if (walking) animator.SetFloat(WalkRate, Mathf.Lerp(.85f, 1.75f, speed / 8f));
            if (meleeLayer < 0) return;

            meleeTime += Time.deltaTime;
            float blendIn = Mathf.Clamp01(meleeTime / MeleeBlendIn);
            float blendOut = Mathf.Clamp01((MeleeDuration - meleeTime) / MeleeBlendOut);
            float blend = Mathf.Min(blendIn, blendOut);
            float weight = Mathf.SmoothStep(0f, 1f, blend);
            meleeWeight = meleeTime < MeleeDuration
                ? weight
                : Mathf.MoveTowards(meleeWeight, 0f, Time.deltaTime / MeleeBlendOut);
            animator.SetLayerWeight(meleeLayer, meleeWeight);
        }
    }
}
