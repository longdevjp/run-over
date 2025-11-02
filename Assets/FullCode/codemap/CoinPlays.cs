using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinPlays : MonoBehaviour
{
    // tu 5-8s sinh ra coin
    // so luong ocin sinh ra khoang 5-15 coin
    // vi tri phia truoc player
    // nhan vat chay qua khong an duoc gi thi xoa coin di
    public Transform player;
    public GameObject coin;
    bool enableSpawn;
    void Start()
    {
        enableSpawn = true;
        
    }

    // Update is called once per frame
    void Update()
    {
        if(enableSpawn){
            enableSpawn = false;

            int soLuong = Random.Range(5,16);

            float coinPosX = player.position.x + Random.Range(15f,30f);
            float coinPosY = Mathf.Sin(coinPosX);

            for(int i=0; i<soLuong; i++){
               Instantiate(coin,new Vector3(coinPosX,coinPosY,0),Quaternion.identity);
               coinPosX++;
               coinPosY = Mathf.Sin(coinPosX);
            }
            

            StartCoroutine(ChoDoiDeSinhCoin());
        }
    }

    IEnumerator ChoDoiDeSinhCoin(){
        float timer = Random.Range(5f,8f);
        yield return new WaitForSeconds(timer);
        enableSpawn = true;

    }
}
