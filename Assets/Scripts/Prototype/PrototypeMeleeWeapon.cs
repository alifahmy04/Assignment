using UnityEngine;
using UnityEngine.InputSystem;

namespace ElementalAnomaly.Prototype
{
    public sealed class PrototypeMeleeWeapon : MonoBehaviour
    {
        [SerializeField] private Transform weaponVisual;
        [SerializeField] private Transform handGrip;
        [SerializeField, Min(0.1f)] private float attackCooldown = 0.55f;
        [SerializeField, Min(0.1f)] private float hitRange = 1.35f;
        [SerializeField, Min(0.1f)] private float hitRadius = 0.55f;
        [SerializeField, Min(1)] private int damage = 1;

        private float cooldownTimer;
        private Quaternion restingRotation;
        private float swingTimer;
        private float impactTimer;
        private bool impactPending;
        private PrototypePlayerController player;
        private PrototypeFireCombat fireCombat;
        private PrototypeSheoVisual sheoVisual;
        public bool IsEquipped { get; private set; } = true;
        private bool CanAttack => IsEquipped && (player == null || !player.InputLocked) &&
                                  (fireCombat == null || !fireCombat.ElementEquipped);

        public void SetEquipped(bool equipped)
        {
            IsEquipped = equipped;
            swingTimer = 0f;
            if (!equipped) CancelPendingSwing();
            UpdateWeaponVisibility();
        }

        private void Awake()
        {
            player = GetComponent<PrototypePlayerController>();
            fireCombat = GetComponent<PrototypeFireCombat>();
            sheoVisual = GetComponent<PrototypeSheoVisual>();
            if (weaponVisual == null)
            {
                Transform existing = transform.Find("Melee Weapon");
                weaponVisual = existing;
            }

            if (weaponVisual != null)
            {
                restingRotation = weaponVisual.localRotation;
            }
        }

        private void Update()
        {
            UpdateWeaponVisibility();
            cooldownTimer -= Time.deltaTime;
            swingTimer -= Time.deltaTime;
            if (impactPending)
            {
                impactTimer -= Time.deltaTime;
                if (!CanAttack) CancelPendingSwing();
                else if (impactTimer <= 0f)
                {
                    impactPending = false;
                    ApplyHit();
                }
            }

            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame ||
                Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame)
            {
                TryAttack();
            }
        }

        private void LateUpdate()
        {
            if (weaponVisual == null) return;
            float swing = swingTimer > 0f ? Mathf.Sin((1f - swingTimer / 0.18f) * Mathf.PI) * 100f : 0f;
            var swingRotation = Quaternion.Euler(swing, 0f, 0f);
            if (handGrip != null)
                weaponVisual.SetPositionAndRotation(handGrip.position, handGrip.rotation * swingRotation);
            else
                weaponVisual.localRotation = restingRotation * swingRotation;
        }

        private void UpdateWeaponVisibility()
        {
            if (weaponVisual == null) return;
            bool visible = IsEquipped && (fireCombat == null || !fireCombat.ElementEquipped);
            if (weaponVisual.gameObject.activeSelf != visible) weaponVisual.gameObject.SetActive(visible);
        }

        private void TryAttack()
        {
            if (!CanAttack) return;
            if (cooldownTimer > 0f)
            {
                return;
            }

            if (sheoVisual != null && sheoVisual.PlayMeleeSwing())
            {
                cooldownTimer = Mathf.Max(attackCooldown, PrototypeSheoVisual.MeleeDuration);
                impactTimer = PrototypeSheoVisual.MeleeContactTime;
                impactPending = true;
                return;
            }

            cooldownTimer = attackCooldown;
            swingTimer = 0.18f;
            ApplyHit();
        }

        private void ApplyHit()
        {
            Vector3 center = transform.position + transform.forward * hitRange + Vector3.up;
            Collider[] hits = Physics.OverlapSphere(center, hitRadius);
            foreach (Collider hit in hits)
            {
                PrototypeDummyEnemy enemy = hit.GetComponentInParent<PrototypeDummyEnemy>();
                if (enemy != null)
                {
                    enemy.TakeDamage(damage);
                }
            }
        }

        private void CancelPendingSwing()
        {
            impactPending = false;
            if (sheoVisual != null) sheoVisual.CancelMeleeSwing();
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position + transform.forward * hitRange + Vector3.up, hitRadius);
        }
    }
}
