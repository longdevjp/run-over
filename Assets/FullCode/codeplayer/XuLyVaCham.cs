using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
//1.3 phải liên kết với textmeshpro phải gọi và sử dụng thư viên TMPro
using TMPro;
public class XuLyVaCham : MonoBehaviour
{
    //asm
    public GameObject coinBullet;
    public Transform gunPos;
    //1.1 tạo 1 biến máu để có thể liên kết với trái tim đã được tag ở trong unity vàng cũng tương tự
    public int Mau = 5;
    public int Vang = 0;

    //1.4 tạo biến cho text
    public TextMeshProUGUI TraiTimText;
    public TextMeshProUGUI VangText;
        public TextMeshProUGUI VangTextOver;

            public GameObject panel, button, text,textOver;
    //1.2 gọi nơi xử lý va chạm


    private void OnTriggerEnter2D(Collider2D collision)
    {

        if(collision.CompareTag("Vang")){
            Vang +=1;
            //1.5 set giá trị text vàng
            VangText.SetText(Vang.ToString());
            VangTextOver.SetText(Vang.ToString());
            Destroy(collision.gameObject);
        }
        if(collision.CompareTag("GaiNhon")){
            Mau --;
            TraiTimText.SetText(Mau.ToString());
        }
        if(Mau ==0 || collision.CompareTag("zzone")){

            Time.timeScale = 0; // dung sence
            panel.SetActive(true);//showpanel
            button.SetActive(true);//show button
            text.SetActive(true);//show text
            textOver.SetActive(true);
        }
        }
    void Update()
    {
       if(Input.GetKeyDown(KeyCode.P)){
                Vang --;
            VangText.SetText(Vang.ToString());

        Instantiate(coinBullet,gunPos.position, Quaternion.identity);
       }
    }

}
