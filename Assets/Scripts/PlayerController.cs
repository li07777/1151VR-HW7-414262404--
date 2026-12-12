
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 8f;

    [Header("Movement Boundary")]
    public float minX = -8f;
    public float maxX = 8f;

    private Rigidbody rb;
    private float horizontal;
    private bool canMove = true;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (!canMove)
            return;

        horizontal = 0f;

        if (Input.GetKey(KeyCode.A) ||
            Input.GetKey(KeyCode.LeftArrow))
        {
            horizontal -= 1f;
        }

        if (Input.GetKey(KeyCode.D) ||
            Input.GetKey(KeyCode.RightArrow))
        {
            horizontal += 1f;
        }
    }

    void FixedUpdate()
    {
        if (!canMove)
            return;

        Vector3 position = rb.position;

        position.x += horizontal
            * moveSpeed * Time.fixedDeltaTime;

        position.x = Mathf.Clamp(
            position.x, minX, maxX
        );

        rb.MovePosition(position);
    }

    // 接收硬幣收集通知
    public void CollectCoin(int amount)
    {
        Debug.Log("Player collected: $" + amount);

        if (GameDirector.Instance != null)
        {
            GameDirector.Instance.AddMoney(amount);
        }
    }

    // 控制角色是否可以移動
    public void SetCanMove(bool value)
    {
        canMove = value;
        horizontal = 0f;
    }
}
