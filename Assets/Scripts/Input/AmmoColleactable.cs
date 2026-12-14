using UnityEngine;

namespace Stealth
{
    public class AmmoColleactable : Collectable
    {
        [SerializeField] private int ammoAmount = 3;

        protected override bool OnCollected(GameObject collectable)
        {

            
            var gun = collectable.GetComponentInChildren<Playergun>(true);
            if (gun == null) return false;
            gun.AddAmmo(ammoAmount);
            Debug.Log("ammo added, pickup should now be destroyed", this);
            return true;
        }
    }
}