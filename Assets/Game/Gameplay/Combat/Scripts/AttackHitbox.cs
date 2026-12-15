using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace KTs.Practice.Scripts
{
    [Serializable]
    public struct HitConfig
    {
        public AttackHitbox Prefab;
        public float Duration;
        public Collider[] Ignore;
    }

    public static class HitService
    {
        public static AttackHitbox Hit(HitConfig config, Vector3 position, Quaternion rotation, Action<Collider> onHit = null,
            Action<Collider> onExit = null)
        {
            var hitbox = Object.Instantiate(config.Prefab, position, rotation);
            hitbox.Ignore = config.Ignore;
            hitbox.onHit = onHit;
            hitbox.onExit = onExit;
            Object.Destroy(hitbox.gameObject, config.Duration);
            return hitbox;
        }
    }

    public class AttackHitbox : MonoBehaviour
    {
        [HideInInspector] public Collider[] Ignore;

        public IReadOnlyList<Collider> Hits => _hits;

        private readonly List<Collider> _hits = new();

        public Action<Collider> onHit;
        public Action<Collider> onExit;

        private void OnTriggerEnter(Collider other)
        {
            if (Array.IndexOf(Ignore, other) < 0)
            {
                _hits.Add(other);
                onHit?.Invoke(other);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (Array.IndexOf(Ignore, other) < 0)
            {
                _hits.Remove(other);
                onExit?.Invoke(other);
            }
        }
    }
}