using System;
using UnityEngine;

namespace Stealth
{
    public class Level1Objective : MonoBehaviour
    {
        public static Level1Objective Instance { get; private set; }

        [SerializeField] private int requiredItems = 1;
        
        public int Collected {get; private set;}
        public bool IsComplete => Collected >= requiredItems;

        public event Action<int, int> OnProgress;

        void Awake()
        {
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }
        
        void Start() => OnProgress?.Invoke(Collected, requiredItems);

        public void ItemCollected()
        {
            Collected++;
            OnProgress?.Invoke(Collected, requiredItems);
            
            Debug.Log("objective collected");
        }
    }
}