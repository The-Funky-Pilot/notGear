using UnityEngine;

namespace Stealth
{
    public class EnemyBaseState : IState
    {

        protected readonly Enemy enemy;
        protected readonly Animator animator;
        
        protected static readonly int IdleHash = Animator.StringToHash("idleMush");
        protected static readonly int WalkHash = Animator.StringToHash("WalkMush");
        protected static readonly int DieHash = Animator.StringToHash("DieMush");
        protected static readonly int RunHash = Animator.StringToHash("RunMush");
        protected static readonly int AttackHash = Animator.StringToHash("AtckMush");
        
        protected const float crossfadeDuration = 0.5f;

        protected EnemyBaseState(Enemy enemy, Animator animator)
        {
            this.enemy = enemy;
            this.animator = animator;
        }
        public virtual void OnEnter()
        {
            //noop
        }

        public virtual void Update()
        {
            //noop
        }

        public virtual void FixedUpdate()
        {
            //noop
        }

        public virtual void OnExit()
        {
            //noop
        }
    }
}