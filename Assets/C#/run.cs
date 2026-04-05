using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class run : MonoBehaviour//2D平面行走
{
    Rigidbody2D a;
    public float speed =5;
    public float sp = 5;
    public float move;
    public float moveY;
   // public Animator animator;
    public bool isrun=true;
    public float body = 0.5f;
    public bool turn;
    void Start()
    {
        a = GetComponent<Rigidbody2D>();
        //通关
        Data.is_over = true;
    }

    void Update()
    {
        if(Input.GetKey(KeyCode.D))
        {
            move = 1;
        }else if(Input.GetKey(KeyCode.A)){
            move = -1;
        }
        else
        {
            move = 0;
        }
        if (Input.GetKey(KeyCode.W))
        {
            moveY = 1;
        }
        else if (Input.GetKey(KeyCode.S))
        {
            moveY = -1;
        }
        else
        {
            moveY = 0;
        }

        //animator.SetFloat("Horizontal",move);
        //animator.SetFloat("Velocity", moveY);
        if (isrun)//可移动
        {
            transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);//固定人物不旋转
            if(turn) transform.rotation = Quaternion.Euler(45.0f, 180f, 0.0f);
            if (move != 0 && moveY != 0)
            {
                transform.position = transform.position + new Vector3(move, moveY, 0) * Time.deltaTime * speed*0.707f;
            }
            else
            {
                transform.position = transform.position + new Vector3(move, moveY, 0) * Time.deltaTime * speed;
            }
            
        }

        if (move != 0)
        {
            speed = sp;
            transform.localScale = new Vector3(move*body, body, body);
        }
        //移动
    }
    //触碰结束游戏
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "die")
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }
}
