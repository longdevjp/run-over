using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class mosterplant2 : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject bullet;
    public Transform bulletPos;
    public float timer;
    Animator animator;
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void PlantShoot(){
        Instantiate(bullet , bulletPos.position,Quaternion.identity);
    }
}
