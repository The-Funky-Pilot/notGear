using System;
using KBCore.Refs;
using UnityEngine;

namespace Stealth
{
    public class Playergun : MonoBehaviour
    {
        [SerializeField, Anywhere] private InputReader input;
        [SerializeField] private Transform gun;
        [SerializeField] private float damage = 100f;
        [SerializeField] private float range = 50f;
        [SerializeField]float fireRate = 0.5f;
        [SerializeField] private LayerMask hitMask = ~0;
        [SerializeField] private int maxAmmo = 3;
        int currentAmmo;

  
        private float nextFireTime;
        private bool IsFiring;
        
        public event Action<int> OnAmmoChanged;

        private void Awake()
        {
            currentAmmo = maxAmmo;
        }

        private void OnEnable() => input.Fire += OnFire;

        private void OnDisable() => input.Fire -= OnFire;
        
        void OnFire(bool pressed) => IsFiring = pressed;

        void Update()
        {
            if (IsFiring && currentAmmo > 0 && Time.time >= nextFireTime) Shoot();
        }

        public void AddAmmo(int amount)
        {
            currentAmmo = Mathf.Min(currentAmmo + amount, maxAmmo);
            OnAmmoChanged.Invoke(currentAmmo);
        }

        void Shoot()
        {
            nextFireTime = Time.time + 1f / fireRate;
            
            currentAmmo--;
            OnAmmoChanged?.Invoke(currentAmmo);
            
            Vector3 origin = gun != null ? gun.position : transform.position + Vector3.up;
            Vector3 direction = transform.forward;
            
            
            var ray = new Ray(origin, direction);
            Vector3 endPoint = origin + direction * range;

            if (Physics.Raycast(ray, out var hit, range, hitMask, QueryTriggerInteraction.Ignore))
            {
                endPoint = hit.point;
                hit.collider.GetComponentInParent<IDamagable>()?.TakeDamage(damage);
            }
            
            Debug.DrawLine(origin, endPoint, Color.red, 1f);
            
            Debug.Log("shotsfired");
        }

        private void OnValidate() => this.ValidateRefs();

    }
}