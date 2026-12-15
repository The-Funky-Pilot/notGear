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
        [SerializeField] private Animator animator;
        [SerializeField] private float shootDuration  = 0.5f;

        [SerializeField] private GameObject gunModel;
        [SerializeField] private ParticleSystem muzzleFlash;
        [SerializeField] CharacterAudio characterAudio;
        
        int currentAmmo;

        private float shootEndTime;
        public bool IsShooting => Time.time < shootEndTime;
        private float nextFireTime;
        private bool IsFiring;
        
        public event Action<int> OnAmmoChanged;

        private void Awake()
        {
            currentAmmo = maxAmmo;
            gunModel.SetActive(false);
        }

        private void OnEnable() => input.Fire += OnFire;

        private void OnDisable() => input.Fire -= OnFire;
        
        void OnFire(bool pressed) => IsFiring = pressed;

        void Update()
        {
            if (IsFiring && currentAmmo > 0 && Time.time >= nextFireTime) Shoot();
            
            if(gunModel.activeSelf && !IsShooting) gunModel.SetActive(false);
        }

        public void AddAmmo(int amount)
        {
            currentAmmo = Mathf.Min(currentAmmo + amount, maxAmmo);
            OnAmmoChanged?.Invoke(currentAmmo);
        }

        void Shoot()
        {
            shootEndTime = Time.time + shootDuration;
            animator.SetTrigger("Shoot");
            gunModel.SetActive(true);
            characterAudio.Attack();
            muzzleFlash.Play();
            
            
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
            
            IsFiring = false;
            
            Debug.Log("shotsfired");
        }

        private void OnValidate() => this.ValidateRefs();

    }
}