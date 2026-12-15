using UnityEngine;
using UnityEngine.AI;

namespace Stealth
{
    public class EnemyChaseState :EnemyBaseState
    {
        private readonly NavMeshAgent agent;
        private readonly Transform player;

        public EnemyChaseState(Enemy enemy, Animator animator, NavMeshAgent agent, Transform player) : base(enemy, animator)
        {
            this.agent = agent;
            this.player = player;
        }

        public override void OnEnter()
        {
            Debug.Log("Chase");
            animator.GetComponent<CharacterAudio>()?.Alert();
            animator.CrossFade(RunHash, crossfadeDuration);
        }

        public override void Update()
        {
            agent.SetDestination(player.position);
        }
    }
}