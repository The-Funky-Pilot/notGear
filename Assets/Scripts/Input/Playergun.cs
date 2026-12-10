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

        private Camera cam;
        private float nextFireTime;
        private bool IsFiring;

        private void Awake() => cam = Camera.main;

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
            
            transform.rotation = Quaternion.Euler(0f, cam.transform.rotation.eulerAngles.y, 0f);
            
            var ray = new Ray(cam.transform.position, cam.transform.forward);
            Vector3 endPoint = ray.origin + ray.direction * range;

            if (Physics.Raycast(ray, out var hit, range, hitMask, QueryTriggerInteraction.Ignore))
            {
                endPoint = hit.point;
                hit.collider.GetComponentInParent<IDamagable>()?.TakeDamage(damage);
            }
            
            Debug.DrawLine(gun != null ? gun.position : transform.position, endPoint, Color.red, 0.1f);
        }

        private void OnValidate() => this.ValidateRefs();

    }
}