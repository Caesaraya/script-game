using UnityEngine;

public class coinspawner : MonoBehaviour
{
    public GameObject coinPrefab;
    public float spawnInterval = 1.5f;
    public float spawnRange = 20f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnCoin), 1f, spawnInterval);
    }

    void SpawnCoin()
    {
        // Posisi acak X dan Z, tapi Y-nya tetap (misalnya 5)
        Vector3 spawnPosition = new Vector3(
            Random.Range(-spawnRange, spawnRange),
            10f, // <- UBAH angka ini untuk membuat lebih tinggi
            Random.Range(-spawnRange, spawnRange)
        );

        Instantiate(coinPrefab, spawnPosition, Quaternion.identity);
    }
}
