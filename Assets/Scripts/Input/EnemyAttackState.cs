using System;
using UnityEngine;
using UnityEngine.AI;

namespace Stealth
{
    public class EnemyAttackState : IState
    {
        const float AimTime = 0.4f;  // delay before the shot fires
        const float Cooldown = 1.5f; // time between shots

        readonly Animator animator;
        readonly NavMeshAgent agent;
        readonly Transform player;
        readonly float damage;
        readonly Func<bool> canShoot;
        private readonly GameObject gunModel;
        private readonly ParticleSystem muzzleFlash;
        readonly CharacterAudio characterAudio;

        float nextAttackTime, fireTime;
        bool shotPending;

        public EnemyAttackState(Animator animator, NavMeshAgent agent, Transform player, float damage, Func<bool> canShoot, GameObject gunModel, ParticleSystem muzzleFlash)
        {
            this.animator = animator;
            this.agent = agent;
            this.player = player;
            this.damage = damage;
            this.canShoot = canShoot;
            this.gunModel = gunModel;
            this.muzzleFlash = muzzleFlash;
            characterAudio = animator.GetComponent<CharacterAudio>();
        }

        public void OnEnter()
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
           
        }

        public void Update()
        {
            Vector3 toPlayer = player.position - agent.transform.position;
            toPlayer.y = 0f;
            if (toPlayer != Vector3.zero) agent.transform.rotation = Quaternion.LookRotation(toPlayer);

            if (Time.time >= nextAttackTime)
            {
                animator.Play("AtckMush", 0, 0f);
                characterAudio.Attack();
                gunModel.SetActive(true);
                nextAttackTime = Time.time + Cooldown;
                fireTime = Time.time + AimTime;
                shotPending = true;
                muzzleFlash.Play();
                
            }

            if (shotPending && Time.time >= fireTime)
            {
                shotPending = false;
                
                if (canShoot()) player.GetComponentInChildren<IDamagable>()?.TakeDamage(damage);
            }
        }

        public void FixedUpdate() { }

        public void OnExit()
        {
            shotPending = false;
            agent.isStopped = false;
            gunModel.SetActive(false);
        }
    }
}