using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//1. camera folow nv

public class zznone : MonoBehaviour
{
    //1.1 mong muốn là camera folow nhân vật
    //1.2 mình cần biết nv mình đang đứng ở đâu thì camera mới theo được nên cần khai báo 1 game object sau đó add player vào để lấy vị trí của nó.
    public Transform player;//1.3 nhân vật của mình
    void Start()
    { 
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector3(player.position.x,-8,0);
    }  
}
