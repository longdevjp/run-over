using UnityEngine;

public class MonsterController : MonoBehaviour
{
    public float moveDistance = 3f; // Khoảng cách di chuyển
    public float moveSpeed = 3f; // Tốc độ di chuyển
    public GameObject monsterSprite; // GameObject chứa sprite của con quái
    private Vector3 originalPosition;
    private Vector3 targetPosition;
    private bool movingRight = true; // Ban đầu, con quái sẽ di chuyển sang phải

    void Start()
    {
        originalPosition = transform.position;
        targetPosition = originalPosition + Vector3.right * moveDistance;
    }

    void Update()
    {
        MoveMonster();
    }

    void MoveMonster()
{
    if (transform == null)
    {
        Debug.LogError("Transform is not assigned!");
        return;
    }

    // Di chuyển con quái
    transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

    // Nếu con quái đến điểm đích
    if (transform.position == targetPosition)
    {
        // Đảo ngược hướng di chuyển
        movingRight = !movingRight;

        // Phản chiếu mặt
        if (transform.localScale != null)
        {
            Vector3 newScale = transform.localScale;
            newScale.x *= -1;
            transform.localScale = newScale;
        }
        else
        {
            Debug.LogError("LocalScale is not assigned!");
        }

        // Cập nhật điểm đích mới
        if (movingRight)
            targetPosition = originalPosition + Vector3.right * moveDistance;
        else
            targetPosition = originalPosition - Vector3.right * moveDistance;
    }
}
}
