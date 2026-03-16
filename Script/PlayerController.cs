using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance; // Để các script khác (như Shop) dễ dàng gọi đến

    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public Rigidbody2D rb;

    [Header("State")]
    public bool isFrozen = false; // Biến dùng để khóa di chuyển khi đang mở UI

    private Vector2 movement;

    private void Awake()
    {
        // Khởi tạo Singleton để gọi PlayerController.Instance từ mọi nơi
        if (Instance == null) Instance = this;
    }

    private void Update()
    {
        // 1. Kiểm tra xem người chơi có đang bị khóa di chuyển không (mở Shop)
        if (isFrozen)
        {
            movement = Vector2.zero; // Ép tốc độ về 0
            return; // Ngắt luôn, không cho chạy các lệnh nhận nút bấm bên dưới
        }

        // 2. Nhận tín hiệu từ bàn phím (W, A, S, D hoặc các phím mũi tên)
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
    }

    private void FixedUpdate()
    {
        // 3. Thực hiện di chuyển nhân vật bằng vật lý
        // Dùng .normalized để khi đi chéo, nhân vật không bị chạy nhanh hơn đi thẳng
        rb.MovePosition(rb.position + movement.normalized * moveSpeed * Time.fixedDeltaTime);
    }
}