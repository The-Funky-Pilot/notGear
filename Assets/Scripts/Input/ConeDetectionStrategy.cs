using UnityEngine;
using Utilities;

namespace Stealth
{
    public class ConeDetectionStrategy : IDetectionStrategy
    {
        private readonly float detectionAngle;
        private readonly float detectionRadius;
        private readonly float innerdetectionRadius;

        public ConeDetectionStrategy(float detectionAngle, float detectionRadius, float innerdetectionRadius)
        {
            this.detectionAngle  = detectionAngle;
            this.detectionRadius =  detectionRadius;
            this. innerdetectionRadius = innerdetectionRadius;
        }

        public bool Excecute(Transform player, Transform detector, CountdownTimer timer)
        {
            if(timer.isRunning) return false;
            
            var directionToPlayer = player.position - detector.position;
            var angleToPlayer = Vector3.Angle(directionToPlayer, detector.forward);
            
            if ((!(angleToPlayer < detectionAngle / 2f) || !(directionToPlayer.magnitude < detectionRadius))
                && !(directionToPlayer.magnitude < innerdetectionRadius))
                return false;
            
            timer.Start();
            return true;
        }
    }
}