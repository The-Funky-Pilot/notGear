using UnityEngine;
using Utilities;

namespace Stealth
{
    public class PlayerDetector : MonoBehaviour
    {
        [SerializeField] float detectionAngle = 60f;
        [SerializeField] float detectionRadius = 10f;
        [SerializeField] float innerdetectionRadius = 5f;
        [SerializeField] float detectionCooldown = 1f;
        
        public Transform player { get; private set; }
        private CountdownTimer detectionTimer;

        IDetectionStrategy detectionStrategy;

        void Start()
        {
            detectionTimer = new CountdownTimer(detectionCooldown);
            player = GameObject.FindWithTag("Player").transform;
            detectionStrategy = new ConeDetectionStrategy(detectionAngle, detectionRadius, innerdetectionRadius);
        }

        void Update() => detectionTimer.Tick(Time.deltaTime);

        public bool canDetectPlayer()
        {
            return detectionTimer.isRunning || detectionStrategy.Excecute(player, transform, detectionTimer);
        }
        
        public void SetDetectionStrategy(IDetectionStrategy detectionStrategy) => this.detectionStrategy = detectionStrategy;
    }
}