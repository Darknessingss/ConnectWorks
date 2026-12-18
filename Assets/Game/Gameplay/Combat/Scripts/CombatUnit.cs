using System;
using UnityEngine;


namespace KTs.Practice.Scripts
{
    public class UnitPhysicsMaterial : PhysicsMaterial
    {
        public readonly CombatUnit Owner;

        public UnitPhysicsMaterial(CombatUnit owner)
        {
            Owner = owner;
        }
    }

    [Serializable]
    public struct UnitConfig
    {
        public int Health;
        public int Defence;
        public int Damage;
    }

    public class CombatUnit : MonoBehaviour
    {
        [SerializeField] private Collider _collider;
        [SerializeField] private HitConfig _hitConfig;
        [SerializeField] private UnitConfig _unitConfig;
        [SerializeField] private Vector3 _hitboxPosition;

        [SerializeField, Min(0)] private int goldReward;
        public PlayerVitalsHud PlayerVitals { get; set; }
        private int bonusDamage;
        [SerializeField] private CombatUnit target;
        [SerializeField] private PlayerMovementController movement;
        [SerializeField] private float attackRange = 5f;
        [SerializeField] private float detectionRange = 10f;
        [SerializeField] private float chaseSpeed = 4.2f;
        private Rigidbody body;
        private Vector3 home;
        private bool chasing;
        [SerializeField] private float attackInterval = 1.6f;
        private float nextAttack;
        private Renderer[] bodies;
        private float flashUntil;
        private MaterialPropertyBlock flash;

        public void SetWeaponDamage(int damage)
        {
            bonusDamage = damage;
        }

        private void FixedUpdate()
        {
            if (!target || _unitConfig.Health <= 0) 
                return;
            if (movement.InputBlocked)
            {
                Move(Vector3.zero);
                return;
            }

            Vector3 offset = target._collider.bounds.center - _collider.bounds.center;
            float elevation = Mathf.Abs(offset.y);
            offset.y = 0f;
            float distance = offset.sqrMagnitude;
            float range = chasing ? detectionRange + 5f : detectionRange;
            Vector3 toHome = home - body.position;
            toHome.y = 0f;

            if (distance > range * range || toHome.sqrMagnitude > 400f || elevation > 5f)
                chasing = false;
            else if (!chasing)
                chasing = CanSeePlayer();

            if (!chasing)
            {
                Move(toHome.sqrMagnitude > 0.25f ? toHome.normalized : Vector3.zero);
                return;
            }

            if (distance > 0.01f) body.MoveRotation(Quaternion.LookRotation(-offset));
            Move(distance > 3.2f * 3.2f ? offset.normalized : Vector3.zero);

            if (distance > attackRange * attackRange || elevation > 3f || Time.time < nextAttack) return;
            if (!CanSeePlayer()) 
                return;
            nextAttack = Time.time + attackInterval;
            target.TakeDamage(_unitConfig.Damage);
        }

        private bool CanSeePlayer()
        {
            return !Physics.Linecast(_collider.bounds.center, target._collider.bounds.center,
                out var hit, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                || hit.collider == target._collider;
        }

        private void Move(Vector3 direction)
        {
            if (direction == Vector3.zero && body.IsSleeping()) return;
            Vector3 velocity = direction * chaseSpeed;
            velocity.y = body.linearVelocity.y;
            body.linearVelocity = velocity;
        }

        private void FlashRed(float duration)
        {
            flashUntil = Time.unscaledTime + duration;
            foreach (var body in bodies) body.SetPropertyBlock(flash);
        }

        private void LateUpdate()
        {
            if (flashUntil == 0 || Time.unscaledTime < flashUntil) return;
            foreach (var body in bodies) body.SetPropertyBlock(null);
            flashUntil = 0;
            if (_unitConfig.Health <= 0 && !PlayerVitals) gameObject.SetActive(false);
        }

        private void Awake()
        {
            if (target)
            {
                body = _collider.attachedRigidbody;
                home = body.position;
            }
            bodies = GetComponentsInChildren<Renderer>(true);
            flash = new MaterialPropertyBlock();
            var red = new Color(1f, 0.035f, 0.025f);
            flash.SetColor("_BaseColor", red);
            flash.SetColor("_Color", red);
            flash.SetColor("_EmissionColor", new Color(0.65f, 0f, 0f));
            _collider.sharedMaterial = new UnitPhysicsMaterial(this);
        }

        public void TakeDamage(int damage)
        {
            if (PlayerVitals != null)
            {
                if (PlayerVitals.TakeDamage(damage)) FlashRed(0.14f);
                return;
            }

            if (_unitConfig.Health <= 0) return;
            (_unitConfig.Defence, damage) = (Mathf.Max(_unitConfig.Defence - damage, 0), Mathf.Max(damage - _unitConfig.Defence, 0));
            _unitConfig.Health -= damage;
            FlashRed(0.15f);

            if (_unitConfig.Health <= 0)
                Die();
        }

        public void Attack()
        {
            int damage = _unitConfig.Damage + bonusDamage;
            HitService.Hit(_hitConfig,
                transform.position + transform.forward * _hitboxPosition.z + transform.right * _hitboxPosition.x,
                transform.rotation,
                onHit: c =>
                {
                    if (c.sharedMaterial is UnitPhysicsMaterial unitPhysicsMaterial)
                    {
                        var unit = unitPhysicsMaterial.Owner;
                        if (unit != this) unit.TakeDamage(damage);
                    }
                });
        }

        private void Die()
        {
            if (body) body.linearVelocity = Vector3.zero;
            _collider.enabled = false;
            if (goldReward > 0)
                WalletService.AddCurrency(Сurrency.CurrencyType.Gold, goldReward);
        }

    }
}
