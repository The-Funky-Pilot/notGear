using UnityEngine;

namespace Stealth
{
    public class ObjectiveCollectable : Collectable
    {
        protected override bool OnCollected(GameObject collectable)
        {
            if (Level1Objective.Instance == null) return false;
            Level1Objective.Instance.ItemCollected();
            return true;
        }
    }
}