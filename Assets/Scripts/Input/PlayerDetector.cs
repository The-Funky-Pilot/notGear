using UnityEngine;
using Utilities;

namespace Stealth
{
    public class PlayerDetector : MonoBehaviour
    {
        [SerializeField] float detectiongAngle = 60f;
        [SerializeField] float detectionRadius = 10f;
        [SerializeField] float innerdetectionRadius = 5f;
        [SerializeField] float detectionCooldown = 1f;
        
        public Transform player { get; private set; }
        private CountdownTimer detectionTimer;

        IDetectionStrategy detectionStrategy;
    }
}