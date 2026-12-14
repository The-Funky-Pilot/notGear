using UnityEngine;

namespace Stealth
{
    public class DeathState : BaseState
    {
        static readonly int Death = Animator.StringToHash("Death");
        
        public DeathState(PlayerController player, Animator animator) : base(player, animator)
        {
            
        }

        public override void OnEnter() => animator.CrossFade(Death, 0.1f);

    }
}