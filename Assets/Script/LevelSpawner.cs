using System.Collections.Generic;
using UnityEngine;

public class LevelSpawner : MonoBehaviour
{
    public GameObject[] segmentPrefabs;
    public Transform player;
    public float segmentLength = 20f;
    public float spawnDistance = 100f;

    private float nextZ = 0f;
    private Queue<GameObject> activeSegments = new Queue<GameObject>();

    void Update()
    {
        // Munculkan jalan baru di depan pemain
        while (nextZ < player.position.z + spawnDistance)
        {
            int index = Random.Range(0, segmentPrefabs.Length);
            GameObject segment = Instantiate(
                segmentPrefabs[index], new Vector3(0, 0, nextZ), Quaternion.identity);
            activeSegments.Enqueue(segment);
            nextZ += segmentLength;
        }

        // Hapus jalan yang sudah terlewat
        if (activeSegments.Peek().transform.position.z + segmentLength < player.position.z - 10f)
        {
            Destroy(activeSegments.Dequeue());
        }
    }
}