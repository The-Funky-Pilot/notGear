using UnityEngine;

namespace Stealth
{
    [CreateAssetMenu(menuName = "Stealth/Sound")]
    public class SoundData : ScriptableObject
    {
        public AudioClip[] clips;
        [Range(0f, 1f)] public float volume = 1f;
        public Vector2 pitch = new(0.95f, 1.05f);

        public void Play(AudioSource source)
        {
            if (clips == null || clips.Length == 0) return;
            source.pitch = Random.Range(pitch.x, pitch.y);
            source.PlayOneShot(clips[Random.Range(0, clips.Length)], volume);
        }
    }
}