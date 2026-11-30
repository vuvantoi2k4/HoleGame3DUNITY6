
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HoleProgressUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private HoleProgression progression;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text xpText;
    [SerializeField] private Slider xpSlider;

    private void Start()
    {
        UpdateUI();
    }

    private void Update()
    {
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (progression == null)
            return;

        if (levelText != null)
        {
            levelText.text = $"LEVEL {progression.CurrentLevel}";
        }

        if (xpText != null)
        {
            xpText.text =
                $"{progression.CurrentXP} / {progression.XPRequired} XP";
        }

        if (xpSlider != null)
        {
            xpSlider.value = progression.Progress;
        }
    }
}
