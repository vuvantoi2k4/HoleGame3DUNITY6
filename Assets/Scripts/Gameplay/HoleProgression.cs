
using UnityEngine;

public class HoleProgression : MonoBehaviour
{
    [Header("Level Settings")]
    [SerializeField] private int currentLevel = 1;
    [SerializeField] private int currentXP = 0;

    [Header("XP Settings")]
    [SerializeField] private int baseXPRequired = 100;
    [SerializeField] private int xpIncreasePerLevel = 50;

    [Header("Hole Growth Settings")]
    [SerializeField] private float initialHoleSize = 1.2f;
    [SerializeField] private float sizeIncreasePerLevel = 0.3f;

    [Header("References")]
    [SerializeField] private Transform holeVisual;
    [SerializeField] private SphereCollider holeCollider;

    private Vector3 initialVisualScale;

    public int CurrentLevel => currentLevel;
    public int CurrentXP => currentXP;

    public int XPRequired =>
        baseXPRequired + (currentLevel - 1) * xpIncreasePerLevel;

    public float CurrentHoleSize =>
        initialHoleSize + (currentLevel - 1) * sizeIncreasePerLevel;

    public float Progress =>
        Mathf.Clamp01((float)currentXP / XPRequired);

    private void Awake()
    {
        if (holeVisual != null)
            initialVisualScale = holeVisual.localScale;

        UpdateHoleSize();
    }

    public void AddXP(int amount)
    {
        if (amount <= 0)
            return;

        currentXP += amount;

        Debug.Log($"Received {amount} XP. Current XP: {currentXP}/{XPRequired}");

        while (currentXP >= XPRequired)
        {
            currentXP -= XPRequired;
            LevelUp();
        }
    }

    private void LevelUp()
    {
        currentLevel++;

        UpdateHoleSize();

        Debug.Log($"LEVEL UP! Current Level: {currentLevel}");
    }

    private void UpdateHoleSize()
    {
        float sizeMultiplier = CurrentHoleSize / initialHoleSize;

        if (holeVisual != null)
        {
            holeVisual.localScale =
                initialVisualScale * sizeMultiplier;
        }

        if (holeCollider != null)
        {
            holeCollider.radius = CurrentHoleSize;
        }

        Debug.Log(
            $"Hole Size Updated: {CurrentHoleSize}"
        );
    }
}
