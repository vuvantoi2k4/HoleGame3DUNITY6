
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private List<GameObject> objectPrefabs;

    [SerializeField] private int initialObjectCount = 40;

    [Header("Spawn Area")]
    [SerializeField]
    private Vector2 spawnAreaSize =
        new Vector2(40f, 40f);

    [SerializeField] private float groundY = 0f;

    private void Start()
    {
        SpawnInitialObjects();
    }

    private void SpawnInitialObjects()
    {
        if (objectPrefabs == null || objectPrefabs.Count == 0)
        {
            Debug.LogError("Object Prefabs list is empty!", this);
            return;
        }

        for (int i = 0; i < initialObjectCount; i++)
        {
            SpawnRandomObject();
        }
    }

    private void SpawnRandomObject()
    {
        int randomIndex = Random.Range(0, objectPrefabs.Count);

        GameObject prefab = objectPrefabs[randomIndex];

        if (prefab == null)
            return;

        Vector3 spawnPosition = GetRandomSpawnPosition();

        GameObject newObject = Instantiate(
            prefab,
            spawnPosition,
            prefab.transform.rotation
        );

        AdjustToGround(newObject);
    }

    private Vector3 GetRandomSpawnPosition()
    {
        float halfX = spawnAreaSize.x / 2f;
        float halfZ = spawnAreaSize.y / 2f;

        float randomX = Random.Range(-halfX, halfX);
        float randomZ = Random.Range(-halfZ, halfZ);

        return new Vector3(randomX, groundY, randomZ);
    }

    private void AdjustToGround(GameObject obj)
    {
        Collider objectCollider = obj.GetComponentInChildren<Collider>();

        if (objectCollider == null)
            return;

        float offsetY = groundY - objectCollider.bounds.min.y;

        obj.transform.position += Vector3.up * offsetY;
    }

    public void RespawnObject(GameObject obj, float delay)
    {
        if (obj == null)
            return;

        StartCoroutine(RespawnCoroutine(obj, delay));
    }

    private IEnumerator RespawnCoroutine(GameObject obj, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (obj == null)
            yield break;

        obj.transform.position = GetRandomSpawnPosition();

        obj.SetActive(true);

        AdjustToGround(obj);

        Debug.Log($"Respawned: {obj.name}");
    }
}
