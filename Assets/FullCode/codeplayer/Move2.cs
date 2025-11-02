using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Move2 : MonoBehaviour
{
    public float moveSpeed = 1f; // Tốc độ di chuyển ban đầu của nhân vật
    public float timeInterval = 5f; // Khoảng thời gian giữa mỗi lần tăng tốc độ
    public Animator animator;
    public bool isRight = true;
    public float jumpForce = 5f; // Lực nhảy của nhân vật
    private Rigidbody2D rb;
    private int jumpCount = 0; // Số lần nhảy
    private bool isGrounded = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Di chuyển nhân vật sang phải
        transform.Translate(Vector2.right * moveSpeed * Time.deltaTime);
        
        // Xử lý NHẢY
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            if (jumpCount < 2) // Kiểm tra số lần nhảy
            {
                Jump();
                jumpCount++; // Tăng số lần nhảy
            }
            
        }
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("miengdat"))
        {
            isGrounded = true; // Đặt isGrounded thành true khi nhân vật chạm đất
            jumpCount = 0; // Reset lại số lần nhảy khi nhân vật chạm đất
        }
    }
    void Jump()
    {
        rb.velocity = Vector2.up * jumpForce;
    }
}
