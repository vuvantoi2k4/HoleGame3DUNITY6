
using UnityEngine;

public class HoleGroundController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform playerHole;
    [SerializeField] private HoleProgression progression;
    [SerializeField] private Renderer groundRenderer;

    [Header("Shader Settings")]
    [SerializeField] private float radiusOffset = 0f;

    private Material groundMaterial;

    private static readonly int HolePositionID =
        Shader.PropertyToID("_HolePosition");

    private static readonly int HoleRadiusID =
        Shader.PropertyToID("_HoleRadius");

    private void Awake()
    {
        if (groundRenderer == null)
        {
            Debug.LogError("Ground Renderer is missing!", this);
            enabled = false;
            return;
        }

        if (playerHole == null || progression == null)
        {
            Debug.LogError("Player Hole or Progression is missing!", this);
            enabled = false;
            return;
        }

        // Create a material instance for this Ground only.
        groundMaterial = groundRenderer.material;
    }

    private void LateUpdate()
    {
        UpdateHolePosition();
        UpdateHoleRadius();
    }

    private void UpdateHolePosition()
    {
        Vector3 position = playerHole.position;

        groundMaterial.SetVector(
            HolePositionID,
            new Vector4(position.x, position.y, position.z, 0f)
        );
    }

    private void UpdateHoleRadius()
    {
        groundMaterial.SetFloat(
            HoleRadiusID,
            progression.CurrentHoleSize + radiusOffset
        );
    }

    private void OnDestroy()
    {
        if (groundMaterial != null)
        {
            Destroy(groundMaterial);
        }
    }
}
