using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class monterPlant : MonoBehaviour
{
    Rigidbody2D rb;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Destroy(gameObject, 3f); // Hủy đối tượng sau 3 giây
    }

    void Update()
    {
        rb.velocity = new Vector2(-2, rb.velocity.y); // Thiết lập vận tốc di chuyển của viên đạn
        rb.AddForce(new Vector2(-4f, rb.velocity.y)); // Thêm một lực cho viên đạn
    }
}
