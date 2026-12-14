using TMPro;
using UnityEngine;

namespace Stealth
{
    public class TimerUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text label;

        void Update()
        {
            if (Level1Objective.Instance == null) return;

            int seconds = Mathf.CeilToInt(Level1Objective.Instance.TimeRemaining);
            label.text = $"{seconds / 60}:{seconds % 60:00}";
        }
    }
}