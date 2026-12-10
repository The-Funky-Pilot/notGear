using System;
using UnityEngine;

namespace Stealth
{
    public interface IDamagable
    {
        void TakeDamage(float damage);
    }

    public class Health : MonoBehaviour, IDamagable
    {
        [SerializeField] float maxHealth = 100f;
        
        public float  currentHealth { get; private set; }
        public float Max => maxHealth;
        public bool isDead => currentHealth <= 0f;

        public event Action<float, float> OnHealthChanged;
        public event Action OnDeath;
        
        void Awake() => currentHealth = maxHealth;

        public void TakeDamage(float damage)
        {
            if (isDead) return;

            currentHealth = Mathf.Max(currentHealth - damage, 0f);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);

            if (isDead) OnDeath?.Invoke();
        }

        public void Heal(float amount)
            {
                if (isDead) return;
                
                currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
                OnHealthChanged.Invoke(currentHealth, maxHealth);
            }

        }
    }
