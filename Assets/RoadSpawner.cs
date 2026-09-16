using System.Collections.Generic;
using UnityEngine;

public class RoadSpawner : MonoBehaviour
{
    [Header("Yol Prefabi")]
    public GameObject straightRoadPrefab;

    [Header("Toplanabilir ve Engeller")]
    public GameObject obstaclePrefab;
    public GameObject crystalPrefab;
    public GameObject shieldPrefab;
    public GameObject magnetPrefab;
    public Transform player;

    [Header("Ayar Değerleri")]
    public int initialTilesCount = 7;
    public float safeDeleteDistance = 50f;

    [Header("Power-Up Ayarları")]
    [Range(0, 100)] public float shieldSpawnChance = 10f;
    [Range(0, 100)] public float magnetSpawnChance = 10f;

    private Vector3 nextSpawnPosition = Vector3.zero;
    private List<GameObject> activeTiles = new List<GameObject>();
    private List<GameObject> activeItems = new List<GameObject>();

    // Kenarlara ve birbirine tam oturan şeritler
    private readonly float[] lanes = { -2.33f, 0f, 2.33f };

    void Start()
    {
        for (int i = 0; i < initialTilesCount; i++)
        {
            SpawnTile(i >= 2);
        }
    }

    void Update()
    {
        if (player == null) return;

        // Oyuncu yaklaştıkça yeni yol parçası ekle
        if (Vector3.Distance(player.position, nextSpawnPosition) < 140f)
        {
            SpawnTile(true);
        }

        // Arkada kalan yolları temizle
        if (activeTiles.Count > 0 && player.position.z - activeTiles[0].transform.position.z > safeDeleteDistance)
        {
            Destroy(activeTiles[0]);
            activeTiles.RemoveAt(0);
        }

        // Arkada kalan eşyaları temizle
        if (activeItems.Count > 0)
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

    void SpawnTile(bool canSpawnObstacle)
    {
        // Sadece düz yol üret
        GameObject tile = Instantiate(straightRoadPrefab, nextSpawnPosition, Quaternion.identity);
        activeTiles.Add(tile);

        RoadTile tileScript = tile.GetComponent<RoadTile>();
        if (tileScript != null && tileScript.endPoint != null)
        {
            nextSpawnPosition = tileScript.endPoint.position;
        }
        else
        {
            nextSpawnPosition += new Vector3(0, 0, 30f);
        }

        if (canSpawnObstacle)
        {
            SpawnPatterns(tile.transform);
        }
    }

    void SpawnPatterns(Transform roadParent)
    {
        int pattern = Random.Range(0, 2);

        if (pattern == 0)
        {
            // İki engel + bir açık şerit
            int openLane = Random.Range(0, lanes.Length);
            for (int i = 0; i < lanes.Length; i++)
            {
                if (i != openLane)
                    SpawnItem(obstaclePrefab, lanes[i], 0.3f, 15f, roadParent);
                else
                    SpawnReward(lanes[i], 15f, roadParent);
            }
        }
        else
        {
            // Zikzak düzeni
            int lane1 = Random.Range(0, lanes.Length);
            int lane2;
            do { lane2 = Random.Range(0, lanes.Length); } while (lane2 == lane1);

            SpawnItem(obstaclePrefab, lanes[lane1], 0.3f, 10f, roadParent);
            SpawnItem(obstaclePrefab, lanes[lane2], 0.3f, 22f, roadParent);

            for (int i = 0; i < lanes.Length; i++)
            {
                if (i != lane1 && i != lane2)
                {
                    SpawnReward(lanes[i], 16f, roadParent);
                    break;
                }
            }
        }
    }

    void SpawnItem(GameObject prefab, float localX, float localY, float localZ, Transform parent)
    {
        if (prefab == null) return;
        Vector3 localPos = new Vector3(localX, localY, localZ);
        GameObject item = Instantiate(prefab, parent.TransformPoint(localPos), parent.rotation);
        activeItems.Add(item);
    }

    void SpawnReward(float localX, float localZ, Transform parent)
    {
        float roll = Random.Range(0f, 100f);

        if (shieldPrefab != null && roll < shieldSpawnChance)
            SpawnItem(shieldPrefab, localX, 0.5f, localZ, parent);
        else if (magnetPrefab != null && roll < (shieldSpawnChance + magnetSpawnChance))
            SpawnItem(magnetPrefab, localX, 0.5f, localZ, parent);
        else if (crystalPrefab != null)
            SpawnItem(crystalPrefab, localX, 0.8f, localZ, parent);
    }
}