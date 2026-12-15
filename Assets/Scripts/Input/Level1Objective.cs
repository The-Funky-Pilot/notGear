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
        [SerializeField] private GameObject deathScreen;
        [SerializeField] private string MainMenu = "MenuScene";
        
        public int Collected {get; private set;}
        public bool IsComplete => Collected >= requiredItems;
        public float TimeRemaining => timer.Remaining;

        public event Action<int, int> OnProgress;

        private CountdownTimer timer;
        private bool screenShown;

        void Awake()
        {
            Instance = this;
            timer = new CountdownTimer(timeLimit);
            timer.OnTimerstop += Respawn;
            Time.timeScale = 1f;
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
            if (screenShown) return;
            screenShown = true;
            
            deathScreen.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 0f;
        }

        public void GoToMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(MainMenu);
        }

        public void Respawn()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}