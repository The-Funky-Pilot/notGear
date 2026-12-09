using System;
using KBCore.Refs;
using Stealth;
using UnityEngine;
using UnityEngine.AI;

namespace Stealth
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class Enemy : MonoBehaviour
    {
        [SerializeField, Self] private NavMeshAgent agent;
        [SerializeField, Child] private Animator animator;
        
        [SerializeField] float wanderRadius = 10f;
        
        StateMachine stateMachine;

        private void OnValidate() => this.ValidateRefs();

        private void Start()
        {
            stateMachine = new StateMachine();
            
            var wanderState = new EnemyWanderState(this, animator, agent, wanderRadius);
            var chaseState = new EnemyChaseState(this, animator, agent, player);
            
            Any(wanderState, new  FuncPredicate(() => true));
            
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
    }
}