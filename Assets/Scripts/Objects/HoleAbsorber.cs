
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HoleAbsorber : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private HoleProgression progression;
    [SerializeField] private ObjectSpawner objectSpawner;
    [SerializeField] private Collider groundCollider;

    [Header("Fall Settings")]
    [SerializeField] private float groundY = 0f;
    [SerializeField] private float fallDepth = 10f;
    [SerializeField] private float maxFallWait = 10f;
    [SerializeField] private float edgeSafetyMargin = 0.1f;

    [Header("Fall Physics")]
    [SerializeField] private float fallAcceleration = 35f;

    private readonly HashSet<AbsorbableObject> fallingObjects = new();

    private void Awake()
    {
        if (progression == null)
            progression = GetComponent<HoleProgression>();

        if (objectSpawner == null)
            objectSpawner = FindAnyObjectByType<ObjectSpawner>();

        if (progression == null)
            Debug.LogError("HoleProgression not found!", this);

        if (objectSpawner == null)
            Debug.LogError("ObjectSpawner not found!", this);

        if (groundCollider == null)
            Debug.LogError("Ground Collider not assigned!", this);
    }


    private void OnTriggerStay(Collider other)
    {
        AbsorbableObject absorbable =
            other.GetComponentInParent<AbsorbableObject>();

        if (absorbable == null || progression == null)
            return;

        if (fallingObjects.Contains(absorbable))
            return;

        if (absorbable.RequiredHoleSize >
            progression.CurrentHoleSize)
            return;

        if (!IsFullyInsideHole(absorbable))
            return;

        StartCoroutine(FallObject(absorbable));
    }

    private bool IsFullyInsideHole(AbsorbableObject absorbable)
    {
        Collider[] colliders =
            absorbable.GetComponentsInChildren<Collider>();

        if (colliders.Length == 0)
            return false;

        Bounds bounds = colliders[0].bounds;

        for (int i = 1; i < colliders.Length; i++)
        {
            bounds.Encapsulate(colliders[i].bounds);
        }

        Vector2 objectPosition = new Vector2(
            bounds.center.x,
            bounds.center.z
        );

        Vector2 holePosition = new Vector2(
            transform.position.x,
            transform.position.z
        );

        float objectRadius = Mathf.Max(
            bounds.extents.x,
            bounds.extents.z
        );

        float allowedRadius =
            progression.CurrentHoleSize
            - objectRadius
            - edgeSafetyMargin;

        if (allowedRadius <= 0f)
            return false;

        float distance = Vector2.Distance(
            objectPosition,
            holePosition
        );

        return distance <= allowedRadius;
    }



    private IEnumerator FallObject(AbsorbableObject absorbable)
    {
        if (absorbable == null || groundCollider == null)
            yield break;

        Rigidbody rb = absorbable.GetComponent<Rigidbody>();

        if (rb == null)
        {
            Debug.LogError(
                $"Rigidbody missing on {absorbable.name}",
                absorbable
            );
            yield break;
        }

        Collider[] objectColliders =
            absorbable.GetComponentsInChildren<Collider>();

        fallingObjects.Add(absorbable);

        // Remove collision between this object and Ground.
        foreach (Collider objectCollider in objectColliders)
        {
            if (objectCollider != null &&
                objectCollider != groundCollider)
            {
                Physics.IgnoreCollision(
                    objectCollider,
                    groundCollider,
                    true
                );
            }
        }

        // Let gravity make the object fall naturally.
        rb.isKinematic = false;
        rb.useGravity = false;

        rb.linearVelocity = Vector3.zero;

        rb.AddForce(
            Vector3.down * fallAcceleration,
            ForceMode.Acceleration
        );

        rb.WakeUp();

        Debug.Log($"Falling: {absorbable.name}");

        float elapsed = 0f;

        while (absorbable != null &&
               absorbable.transform.position.y > groundY - fallDepth &&
               elapsed < maxFallWait)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }

        if (absorbable != null)
        {
            if (absorbable.transform.position.y > groundY - fallDepth)
            {
                Debug.LogWarning(
                    $"Fall timeout: {absorbable.name}"
                );
            }

            CompleteAbsorption(absorbable, objectColliders);
        }
    }

    private void CompleteAbsorption(
        AbsorbableObject absorbable,
        Collider[] objectColliders)
    {
        int xp = absorbable.ScoreValue;

        Debug.Log($"Absorbed: {absorbable.name} | XP: {xp}");

        progression.AddXP(xp);

        // Restore collision before respawning.
        foreach (Collider objectCollider in objectColliders)
        {
            if (objectCollider != null &&
                groundCollider != null)
            {
                Physics.IgnoreCollision(
                    objectCollider,
                    groundCollider,
                    false
                );
            }
        }

        fallingObjects.Remove(absorbable);

        if (objectSpawner != null)
        {
            objectSpawner.RespawnObject(
                absorbable.gameObject,
                absorbable.RespawnDelay
            );

            absorbable.gameObject.SetActive(false);
        }
    }
}
