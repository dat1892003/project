using UnityEngine;

public class sw : MonoBehaviour
{
    public GameObject pipePrefab;
    public float spawnInterval = 5f;
    public float gapSize = 2.5f; // khoản trông giữa 2 cột
    public float yMin = -2f;
    public float yMax = 2f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating("SpawnPipe", 1f, spawnInterval);
    }

    void SpawnPipe()
    {
        float yOffset = Random.Range(yMin, yMax);
        Vector3 spawnPos = new Vector3(transform.position.x, yOffset, 0);
        Instantiate(pipePrefab, spawnPos, Quaternion.identity);
    }

}
