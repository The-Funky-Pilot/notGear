using UnityEngine;

namespace Stealth
{
    [RequireComponent(typeof(AudioSource))]
    public class CharacterAudio : MonoBehaviour
    {
        [SerializeField] SoundData footstep, attack, die, alert;
        [SerializeField] private float alertCooldown = 3f;
        private float nextAlertTime;
        AudioSource source;

        void Awake() => source = GetComponent<AudioSource>();
        
        public void Alert()
        {
            if (Time.time < nextAlertTime) return;
            nextAlertTime = Time.time + alertCooldown;
            alert?.Play(source);
        }

        public void Footstep(AnimationEvent evt)
        {
            if (evt.animatorClipInfo.weight < 0.5f) return;
            footstep?.Play(source);
        }

        public void Attack() => attack?.Play(source);
        public void Die() => die?.Play(source);
    }
}