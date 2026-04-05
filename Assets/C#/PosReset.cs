using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms;

public class PosReset : MonoBehaviour
{
    public int reX = 0;
    public int reY = 0;
    public int speedX = 0;
    public int speedY = 0;
    public Collider2D coll;

    void Start()
    {
        
    }

   
    void Update()
    {
         transform.localPosition += new Vector3(speedX, speedY, 0);
        //UI
        if(this.gameObject.GetComponent<Collider2D>().IsTouching(coll)){
            transform.localPosition = new Vector3(reX, reY, 0);
        }
    }
    //private void OnTriggerEnter2D(Collider2D collision)
    //{
        //if (collision.tag == "die")
        //{
        //    transform.position = new Vector3(reX, reY, 0);
        //}
    //}

}
