using UnityEngine;

namespace Stealth
{
    public class AmmoColleactable : Collectable
    {
        [SerializeField] private int ammoAmount = 3;

        protected override bool OnCollected(GameObject collectable)
        {
            var gun = collectable.GetComponent<Playergun>();
            if (gun == null) return false;
            gun.AddAmmo(ammoAmount);
            return true;
        }
    }
}