
using UnityEngine;

public class CoinController : MonoBehaviour
{
    [Header("Coin Settings")]
    public int value = 1000;

    [Header("Falling Settings")]
    public float speed = 4f;
    public float destroyY = -2f;

    [Header("Rotation Settings")]
    public float rotationSpeed = 120f;

    [Header("Collect Effects")]
    public GameObject collectEffect;
    public float effectScale = 2.5f;
    public float effectDuration = 2f;

    private bool collected = false;

    void Update()
    {
        if (collected)
            return;

        // 硬幣向下掉落
        transform.position += Vector3.down
            * speed * Time.deltaTime;

        // 硬幣旋轉
        transform.Rotate(
            Vector3.up,
            rotationSpeed * Time.deltaTime,
            Space.World
        );

        // 超出畫面自動刪除
        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected)
            return;

        // 尋找玩家控制器
        PlayerController player =
            other.GetComponentInParent<PlayerController>();

        if (player == null)
            return;

        collected = true;

        // 更新金錢
        player.CollectCoin(value);

        // 播放收集音效
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayCoinSound(value);
        }

        // 產生收集特效
        if (collectEffect != null)
        {
            GameObject effect = Instantiate(
                collectEffect,
                transform.position,
                Quaternion.identity
            );

            // 放大特效
            effect.transform.localScale =
                Vector3.one * effectScale;

            // 自動刪除特效
            Destroy(effect, effectDuration);
        }

        Debug.Log("Collected: $" + value);

        // 刪除硬幣
        Destroy(gameObject);
    }
}
