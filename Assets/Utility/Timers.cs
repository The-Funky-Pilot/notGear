using System;
using UnityEngine;

namespace Utilities
{
    public abstract class Timer
    {
        protected float  initialTime;
        
        protected float  Time { get; set; }
        
        public bool isRunning { get; protected set; }
        
        public float progress => Time / initialTime;
        
        public Action OnTimerStart = delegate { };
        public Action OnTimerstop = delegate { };

        protected Timer(float value)
        {
            initialTime = value;
            isRunning = false;
        }

        public void Start()
        {
            Time = initialTime;
            if (!isRunning)
            {
                isRunning = true;
                OnTimerStart.Invoke();
            }
        }

        public void Stop()
        {
            if (isRunning)
            {
                isRunning = false;
                OnTimerstop.Invoke();
            }
        }
        
        public void Resume()    => isRunning = true;
        public void Pause()    => isRunning = false;
        
        public abstract void Tick(float deltaTime);
    }

    public class CountdownTimer : Timer
    {
        public CountdownTimer(float value) : base(value) { }

        public override void Tick(float deltaTime)
        {
            if (isRunning && Time > 0)
            {
                Time -= deltaTime;
            }

            if (isRunning && Time <= 0)
            {
                Stop();
            }
        }
        
        public bool isFinished => Time <= 0;
        
        public float Remaining => Mathf.Max(Time, 0f); 
        
        public void reset() => Time = initialTime;

        public void Reset(float newTime)
        {
            initialTime = newTime; 
            reset();
        }
        }

    public class StopwatchTimer : Timer
    {
        public StopwatchTimer() : base(0) { }

        public override void Tick(float deltaTime)
        {
            if (isRunning)
            {
                Time += deltaTime;
            }
        }
        
        public void Reset() => Time = 0;
        
        public float GetTime() => Time;
    }
}

