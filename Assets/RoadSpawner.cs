using System.Collections.Generic;
using UnityEngine;

public class RoadSpawner : MonoBehaviour
{
    [Header("Kalıplar ve Oyuncu")]
    public GameObject roadTilePrefab;
    public GameObject obstaclePrefab;
    public GameObject crystalPrefab;
    public GameObject shieldPrefab;
    public GameObject magnetPrefab;
    public Transform player;

    [Header("Ayar Değerleri")]
    public float tileLength = 30f;
    public int initialTilesCount = 5;
    public float safeDeleteDistance = 35f;

    [Header("Power-Up Ayarları")]
    [Range(0, 100)] public float shieldSpawnChance = 10f;
    [Range(0, 100)] public float magnetSpawnChance = 10f;

    private float nextSpawnZ = 0f;
    private List<GameObject> activeTiles = new List<GameObject>();
    private List<GameObject> activeItems = new List<GameObject>(); // Üretilen tüm engel ve ödüller
    private readonly float[] lanes = { -2f, 0f, 2f };

    void Start()
    {
        for (int i = 0; i < initialTilesCount; i++)
        {
            SpawnTile(i >= 2);
        }
    }

    void Update()
    {
        // Yeni yol üretimi
        if (player != null && player.position.z + (initialTilesCount * tileLength / 2) > nextSpawnZ)
        {
            SpawnTile(true);
        }

        // Arkada kalan yolları silme
        if (player != null && activeTiles.Count > 0 && player.position.z - activeTiles[0].transform.position.z > safeDeleteDistance)
        {
            Destroy(activeTiles[0]);
            activeTiles.RemoveAt(0);
        }

        // Arkada kalan nesneleri (engel, yem, güçlendirici) temizleme
        if (player != null && activeItems.Count > 0)
        {
            for (int i = activeItems.Count - 1; i >= 0; i--)
            {
                if (activeItems[i] == null)
                {
                    activeItems.RemoveAt(i);
                }
                else if (player.position.z - activeItems[i].transform.position.z > safeDeleteDistance)
                {
                    Destroy(activeItems[i]);
                    activeItems.RemoveAt(i);
                }
            }
        }
    }

    void SpawnTile(bool spawnObstacle)
    {
        GameObject tile = Instantiate(roadTilePrefab, new Vector3(0, 0, nextSpawnZ), Quaternion.identity);
        activeTiles.Add(tile);

        if (spawnObstacle)
        {
            int pattern = Random.Range(0, 2);

            if (pattern == 0)
            {
                // DESEN 1: Çiftli Engel + 1 Açık Şerit
                int openLane = Random.Range(0, lanes.Length);

                for (int i = 0; i < lanes.Length; i++)
                {
                    if (i != openLane)
                    {
                        SpawnObstacle(lanes[i], nextSpawnZ);
                    }
                    else
                    {
                        SpawnReward(lanes[i], nextSpawnZ);
                    }
                }
            }
            else
            {
                // DESEN 2: Zikzak Düzeni
                int lane1 = Random.Range(0, lanes.Length);
                int lane2;
                do { lane2 = Random.Range(0, lanes.Length); } while (lane2 == lane1);

                SpawnObstacle(lanes[lane1], nextSpawnZ - 5f);
                SpawnObstacle(lanes[lane2], nextSpawnZ + 7f);

                for (int i = 0; i < lanes.Length; i++)
                {
                    if (i != lane1 && i != lane2)
                    {
                        SpawnReward(lanes[i], nextSpawnZ + 1f);
                        break;
                    }
                }
            }
        }

        nextSpawnZ += tileLength;
    }

    void SpawnObstacle(float x, float z)
    {
        if (obstaclePrefab == null) return;
        Vector3 pos = new Vector3(x, 0.5f, z);
        GameObject obs = Instantiate(obstaclePrefab, pos, Quaternion.identity);
        activeItems.Add(obs);
    }

    void SpawnReward(float x, float z)
    {
        float roll = Random.Range(0f, 100f);

        if (shieldPrefab != null && roll < shieldSpawnChance)
        {
            Vector3 pos = new Vector3(x, 0.6f, z);
            GameObject s = Instantiate(shieldPrefab, pos, Quaternion.identity);
            activeItems.Add(s);
        }
        else if (magnetPrefab != null && roll < (shieldSpawnChance + magnetSpawnChance))
        {
            Vector3 pos = new Vector3(x, 0.6f, z);
            GameObject m = Instantiate(magnetPrefab, pos, Quaternion.identity);
            activeItems.Add(m);
        }
        else if (crystalPrefab != null)
        {
            Vector3 pos = new Vector3(x, 1.5f, z);
            GameObject c = Instantiate(crystalPrefab, pos, Quaternion.identity);
            activeItems.Add(c);
        }
    }
}