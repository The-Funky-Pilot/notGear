using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using Utilities;

namespace Stealth
{
    public class Level1Objective : MonoBehaviour
    {
        public static Level1Objective Instance { get; private set; }

        [SerializeField] private int requiredItems = 1;
        [SerializeField] private float timeLimit = 60f;
        [SerializeField] private Health health;
        [SerializeField] private float DeathDelay = 2f;
        
        public int Collected {get; private set;}
        public bool IsComplete => Collected >= requiredItems;
        public float TimeRemaining => timer.Remaining;

        public event Action<int, int> OnProgress;

        private CountdownTimer timer;

        void Awake()
        {
            Instance = this;
            timer = new CountdownTimer(timeLimit);
            timer.OnTimerstop += HandleTimerStop;
        }

        private void OnEnable() => health.OnDeath += HandleDeath;
        private void OnDisable() => health.OnDeath -= HandleDeath;


        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        void Start()
        {
            timer.Start();
            OnProgress?.Invoke(Collected, requiredItems);
        }
        
        void Update() => timer.Tick(Time.deltaTime);

        public void ItemCollected()
        {
            Collected++;
            OnProgress?.Invoke(Collected, requiredItems);
            
            Debug.Log("objective collected");
        }

        private void HandleDeath()
        {
         timer.Pause();
         Invoke(nameof(HandleTimerStop), DeathDelay);
        }

        private void HandleTimerStop()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}