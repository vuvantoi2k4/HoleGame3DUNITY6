
using UnityEngine;

public class AbsorbableObject : MonoBehaviour
{
    [Header("Object Settings")]
    [SerializeField] private float requiredHoleSize = 0.5f;
    [SerializeField] private int scoreValue = 10;

    [Header("Respawn Settings")]
    [SerializeField] private float respawnDelay = 10f;

    public float RequiredHoleSize => requiredHoleSize;
    public int ScoreValue => scoreValue;
    public float RespawnDelay => respawnDelay;
}
