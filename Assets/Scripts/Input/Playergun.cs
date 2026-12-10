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

  
        private float nextFireTime;
        private bool IsFiring;



        private void OnEnable() => input.Fire += OnFire;

        private void OnDisable() => input.Fire -= OnFire;
        
        void OnFire(bool pressed) => IsFiring = pressed;

        void Update()
        {
            if (IsFiring && Time.time >= nextFireTime) Shoot();
        }

        void Shoot()
        {
            nextFireTime = Time.time + 1f / fireRate;
            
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