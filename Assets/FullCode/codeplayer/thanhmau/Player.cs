using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public ThanhMau thanhMau;
    public float luongMauHienTai;
    public float luongMauToiDa = 5;
    void Start()
    {
        luongMauHienTai = luongMauToiDa;
        thanhMau.capNhatThanhMau(luongMauHienTai,luongMauToiDa);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("GaiNhon")){
        luongMauHienTai -= 1;
        thanhMau.capNhatThanhMau(luongMauHienTai,luongMauToiDa);
        if(luongMauHienTai < 0)
        {
            Destroy(this.gameObject);
        }
        }

    }
}