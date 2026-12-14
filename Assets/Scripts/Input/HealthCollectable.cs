using UnityEngine;

namespace Stealth
{
    public class HealthCollectable : Collectable
    {
        [SerializeField] private float healAmount = 30f;

        protected override bool OnCollected(GameObject collectable)
        {
            var health = collectable.GetComponent<Health>();
            if (health != null || health.currentHealth >= health.Max) return false;
            
            health.Heal(healAmount);
            return true;
        }
        
    }
}