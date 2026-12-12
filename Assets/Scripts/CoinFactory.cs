
using UnityEngine;

public class CoinFactory : MonoBehaviour
{
    [Header("Coin Prefabs")]
    public GameObject goldCoinPrefab;
    public GameObject silverCoinPrefab;
    public GameObject copperCoinPrefab;

    [Header("Spawn Settings")]
    public float interval = 0.7f;
    public float speed = 4f;

    [Header("Spawn Position")]
    public float minX = -8f;
    public float maxX = 8f;
    public float spawnY = 8f;
    public float spawnZ = 0f;

    [Header("Coin Spawn Rate (%)")]
    public float goldRate = 10f;
    public float silverRate = 30f;
    public float copperRate = 60f;

    private float timer = 0f;

    private bool isSpawning = true;

    void Update()
    {
        if (!isSpawning)
            return;

        timer += Time.deltaTime;

        if (timer >= interval)
        {
            SpawnCoin();
            timer = 0f;
        }
    }

    void SpawnCoin()
    {
        // 隨機選擇 X 軸位置
        float randomX = Random.Range(minX, maxX);

        Vector3 spawnPosition = new Vector3(
            randomX,
            spawnY,
            spawnZ
        );

        // 隨機選擇硬幣種類
        float totalRate = goldRate + silverRate + copperRate;

        if (totalRate <= 0f)
            return;

        float randomValue = Random.Range(0f, totalRate);

        GameObject selectedPrefab = null;

        if (randomValue < goldRate)
        {
            selectedPrefab = goldCoinPrefab;
        }
        else if (randomValue < goldRate + silverRate)
        {
            selectedPrefab = silverCoinPrefab;
        }
        else
        {
            selectedPrefab = copperCoinPrefab;
        }

        // 產生硬幣
        if (selectedPrefab != null)
        {
            GameObject coin = Instantiate(
                selectedPrefab,
                spawnPosition,
                selectedPrefab.transform.rotation
            );

            // 設定掉落速度
            CoinController controller =
                coin.GetComponent<CoinController>();

            if (controller != null)
            {
                controller.speed = speed;
            }
            else
            {
                Debug.LogError(
                    "CoinController is missing on prefab!"
                );
            }
        }
    }

    // 停止產生硬幣
    public void StopSpawning()
    {
        isSpawning = false;
    }

    // 重新開始產生硬幣
    public void StartSpawning()
    {
        isSpawning = true;
        timer = 0f;
    }
}
