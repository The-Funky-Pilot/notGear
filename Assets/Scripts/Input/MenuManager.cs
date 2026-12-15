using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Stealth
{
    public class MainMenu : MonoBehaviour
    {
        [SerializeField] string firstLevel = "Level1";
        [SerializeField] AudioSource audioSource;
        [SerializeField] AudioClip clickClip;
        [SerializeField, Range(0f, 1f)] float volume = 0.7f;
        [SerializeField] float delay = 0.25f;

        bool busy;

        void Start()
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void Play() => StartCoroutine(ClickThen(() => SceneManager.LoadScene(firstLevel)));

        public void Quit() => StartCoroutine(ClickThen(() =>
        {
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }));

        IEnumerator ClickThen(System.Action action)
        {
            if (busy) yield break;
            busy = true;

            if (clickClip != null) audioSource.PlayOneShot(clickClip, volume);
            yield return new WaitForSecondsRealtime(delay);

            action();
            busy = false;
        }
    }
}