using System;
using KBCore.Refs;
using Stealth;
using UnityEngine;
using UnityEngine.AI;

namespace Stealth
{
    [RequireComponent(typeof(NavMeshAgent))]
    [RequireComponent(typeof(PlayerDetector))]
    public class Enemy : MonoBehaviour
    {
        [SerializeField, Self] private NavMeshAgent agent;
        [SerializeField, Self] private PlayerDetector playerDetector;
        [SerializeField, Child] private Animator animator;
        [SerializeField] Transform muzzle;
        [SerializeField] float attackRange = 10f;
        [SerializeField] float attackDamage = 10f;
        [SerializeField] private GameObject gunModel;
        [SerializeField] private ParticleSystem muzzleFlash;
        
        [SerializeField] Transform[] waypoints;
        [SerializeField] float waitTime = 2f;

        [SerializeField, Self] private Health health;

        void OnEnable() => health.OnDeath += Die;

        private void OnDisable() => health.OnDeath -= Die;

        void Die()
        {
            agent.enabled = false;
            enabled = false;
            animator.Play("DieMush");
            Destroy(gameObject, 3f);
        }



        StateMachine stateMachine;

        private void OnValidate() => this.ValidateRefs();

        private void Start()
        {
            gunModel.SetActive(false);
            
            stateMachine = new StateMachine();
            
            var wanderState = new EnemyPatrolState(this, animator, agent, waypoints, waitTime);
            var chaseState = new EnemyChaseState(this, animator, agent, playerDetector.player);
            var attackState = new EnemyAttackState(animator, agent, playerDetector.player, attackDamage, CanShoot, gunModel, muzzleFlash);
            
            At(wanderState, chaseState, new FuncPredicate(() => playerDetector.canDetectPlayer()));
            At(chaseState, wanderState, new FuncPredicate(() => !playerDetector.canDetectPlayer()));
            At(chaseState, attackState, new FuncPredicate(() => playerDetector.canDetectPlayer() && CanShoot()));
            At(attackState, chaseState, new FuncPredicate(() => !playerDetector.canDetectPlayer() || !CanShoot()));
            
            stateMachine.SetState(wanderState);
        }
        void At(IState from, IState to, IPredicate condition) => stateMachine.AddTransition(from, to, condition);
        void Any(IState to, IPredicate condition) => stateMachine.AddAnyTransition(to, condition);

        private void Update()
        {
            stateMachine.update();
        }

        private void FixedUpdate()
        {
            stateMachine.FixedUpdate();
        }
        
        bool CanShoot()
        {
            Vector3 direction = playerDetector.player.position + Vector3.up - muzzle.position;

            return Physics.Raycast(muzzle.position, direction.normalized, out var hit, attackRange, ~0, QueryTriggerInteraction.Ignore)
                   && hit.collider.GetComponentInParent<PlayerController>() != null;
        }
    }
}