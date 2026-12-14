using UnityEngine;
using UnityEngine.AI;
using Utilities;

namespace Stealth
{
    public class EnemyPatrolState : EnemyBaseState
    {
        private readonly NavMeshAgent agent;
        private readonly Transform[] waypoints;
        private readonly CountdownTimer waitTimer;

        private int currentIndex;

        private bool isWaiting;

        public EnemyPatrolState(Enemy enemy, Animator animator, NavMeshAgent agent, Transform[] waypoints, float waitTime)
            : base(enemy, animator)
        {
            this.agent = agent;
            this.waypoints = waypoints;
            waitTimer = new CountdownTimer(waitTime);
        }

        public override void OnEnter()
        {
            
            isWaiting = false;
            
            if (waypoints == null || waypoints.Length == 0)
            {
                animator.CrossFade(IdleHash, crossfadeDuration);
                return;
            }
            
            animator.CrossFade(WalkHash, crossfadeDuration);
            agent.SetDestination(waypoints[currentIndex].position);
        }

        public override void Update()
        {
            if (waypoints == null || waypoints.Length == 0) return;

            if (isWaiting)
            {
                waitTimer.Tick(Time.deltaTime);

                if (waitTimer.isFinished)
                {
                    isWaiting = false;
                    currentIndex = (currentIndex + 1) % waypoints.Length;
                    agent.SetDestination(waypoints[currentIndex].position);
                    animator.CrossFade(WalkHash, crossfadeDuration);
                }

                return;
            }

            if (HadReachedDestination())
            {
                isWaiting = true;
                waitTimer.Start();
                animator.CrossFade(IdleHash, crossfadeDuration);
            }
        }

        bool HadReachedDestination()
        {
            return !agent.pathPending
                && agent.remainingDistance <= agent.stoppingDistance
                && (!agent.hasPath || agent.velocity.sqrMagnitude == 0f);
        }


        /*private readonly NavMeshAgent agent;
        private readonly Vector3 startpoint;
        private readonly float wanderRadius;

        public EnemyWanderState(Enemy enemy, Animator animator, NavMeshAgent agent, float wanderRadius) : base(enemy, animator)
        {
            this.agent = agent;
            this.startpoint = enemy.transform.position;
            this.wanderRadius = wanderRadius;
        }

        public override void OnEnter()
        {
            Debug.Log("wander");
            animator.CrossFade(WalkHash, crossfadeDuration);
        }

        public override void Update()
        {
            if (HasReachedDestination())
            {
                var randomDirection = Random.insideUnitSphere * wanderRadius;
                randomDirection += startpoint;
                NavMeshHit hit;
                NavMesh.SamplePosition(randomDirection, out hit, wanderRadius, 1);
                var finalPosition  = hit.position;

                agent.SetDestination(finalPosition);
            }
        }

        private bool HasReachedDestination()
        {
            return !agent.pathPending
                && agent.remainingDistance <= agent.stoppingDistance
                && (!agent.hasPath || agent.velocity.sqrMagnitude == 0f);
        }*/
    }
}