using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject[] obstaclePrefabs; // Obstacles 3ma methana slots 3ta danna
    public GameObject coinPrefab;
    public GameObject starPrefab;

    [Header("Spawn Settings")]
    public float spawnRate = 2f;
    public float spawnX = 10f; // Screen eken dakunu paththe durama
    public float groundLevel = -3.5f; // Inspector eken meka Fox ge bima mattamata match karanna

    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnRate)
        {
            SpawnObject();
            timer = 0;
        }
    }

    void SpawnObject()
    {
        float chance = Random.value;

        if (chance < 0.6f) // 60% Chance: Obstacles (Fox ge line ekatama)
        {
            // Z agaya aniwarenma 0f thiyanna Background ekata wahenne nathi wenna
            Vector3 spawnPos = new Vector3(spawnX, groundLevel, 0f);

            if (obstaclePrefabs.Length > 0)
            {
                int randomIndex = Random.Range(0, obstaclePrefabs.Length);
                Instantiate(obstaclePrefabs[randomIndex], spawnPos, Quaternion.identity);
            }
        }
        else if (chance < 0.9f) // 30% Chance: Coins (Fox ta jump karala ganna puluwan height ekata)
        {
            // Bima mattame indan 1.5 indan 3.0 wenakan random height ekaka spawn wenawa
            float coinY = groundLevel + Random.Range(1.5f, 3.0f);
            Vector3 spawnPos = new Vector3(spawnX, coinY, 0f);
            Instantiate(coinPrefab, spawnPos, Quaternion.identity);
        }
        else // 10% Chance: Stars (Godak udin ena widiyata)
        {
            float starY = groundLevel + 4.0f;
            Vector3 spawnPos = new Vector3(spawnX, starY, 0f);
            Instantiate(starPrefab, spawnPos, Quaternion.identity);
        }
    }
}