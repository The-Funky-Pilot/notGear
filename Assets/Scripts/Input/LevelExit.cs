using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Stealth
{
    [RequireComponent(typeof(Collider))]
    public class LevelExit : MonoBehaviour
    {
        [SerializeField] string levelName;

        private void Reset() => GetComponent<Collider>().isTrigger = true;

        private void OnTriggerEnter(Collider other)
        {
            if(other.GetComponentInParent<PlayerController>() == null) return;

            if (Level1Objective.Instance != null && !Level1Objective.Instance.IsComplete)
            {
                return;
            }
            SceneManager.LoadScene(levelName);
        }

    }
}