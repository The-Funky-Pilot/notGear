using UnityEngine;

namespace Stealth
{
    [RequireComponent(typeof(Collider))]
    public abstract class Collectable : MonoBehaviour, ICollectable
    {
        
        
    void reset() => GetComponent<Collider>().isTrigger = true;

    void OnTriggerEnter(Collider other)
    {
        var player = other.GetComponentInParent<PlayerController>();
        if (player == null) return;
        
        Collect(player.gameObject);
    } 
    
    public void Collect(GameObject collectable)
    {
        if (OnCollected(collectable)) Destroy(gameObject);
    }
    protected abstract bool OnCollected(GameObject collectable);
    } 
}