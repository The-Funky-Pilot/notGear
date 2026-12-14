using UnityEngine;

namespace Stealth
{
    [RequireComponent(typeof(AudioSource))]
    public class CharacterAudio : MonoBehaviour
    {
        [SerializeField] private SoundData footstep;
        [SerializeField] private SoundData die;
        [SerializeField] private SoundData attack;
        AudioSource source;

        void Awake() => source = GetComponent<AudioSource>();

        public void Footstep() => footstep?.Play(source);
        public void Attack() => attack?.Play(source);
        public void Die() => die?.Play(source);
    }
}