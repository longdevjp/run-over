using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomGround : MonoBehaviour
{
    public Transform player;
    public List<GameObject> ground;
    public List<GameObject> monsters;
    private Vector2 nextPos;
    private Vector2 endPos;
    private float rd;
    private int id;
    private int groundLen;
    private int groundCount; // Biến đếm số mảnh đất đã tạo

    void Start()
    {
        endPos = new Vector2(10f, 0f);
        groundCount = 0;

        for (int i = 0; i < 5; i++)
        {
            GenerateGround();
        }
    }

    void Update()
    {
        if (Vector2.Distance(player.position, endPos) < 100)
        {
            for (int i = 0; i < 5; i++)
            {
                GenerateGround();

                // Sau mỗi 3 mảnh đất, tạo ra một con quái
                groundCount++;
                if (groundCount % 2 == 0)
                {
                    int monsterIndex = Random.Range(0, monsters.Count);
                    Instantiate(monsters[monsterIndex], new Vector2(nextPos.x + 5f, 0f), Quaternion.identity);
                }
            }
        }
    }

    void GenerateGround()
    {
        rd = Random.Range(5f, 7f);
        nextPos = new Vector2(endPos.x + rd, 0.5f);
        id = Random.Range(0, ground.Count);
        Instantiate(ground[id], nextPos, Quaternion.identity, transform);
        
        switch (id)
        {
            case 0:
                groundLen = 9;
                break;
            case 1:
                groundLen = 11;
                break;
            case 2:
                groundLen = 11;
                break;
            case 3:
                groundLen = 14;
                break;
            case 4:
                groundLen = 14;
                break;
        }

        endPos = new Vector2(nextPos.x + groundLen, 0f);
    }
}
