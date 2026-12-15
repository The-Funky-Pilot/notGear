using UnityEngine;

namespace Stealth
{
    [RequireComponent(typeof(AudioSource))]
    public class CharacterAudio : MonoBehaviour
    {
        [SerializeField] SoundData footstep, attack, die;
        AudioSource source;

        void Awake() => source = GetComponent<AudioSource>();

        public void Footstep(AnimationEvent evt)
        {
            if (evt.animatorClipInfo.weight < 0.5f) return;
            footstep?.Play(source);
        }

        public void Attack() => attack?.Play(source);
        public void Die() => die?.Play(source);
    }
}