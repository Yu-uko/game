using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using Unity.Burst.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class light : MonoBehaviour
{
    public List<Transform> it;
    public List<int> points;
    public GameObject win;
    public int xLine = 3;
    public int yLine = 3;
    public Text countText;
    public Text jitu=null;
    public bool flag = false;
    public static int count = 0;
    public Animator[] animator;
    public List<int> form;
    private int jt = 0;
    public AudioSource ji1;
    public AudioSource tu1;
    // Start is called before the first frame update
    void Start()
    {
        win.SetActive(false);
        //初始遍历所有点
        for (int i = 0; i < xLine * yLine; i++)
        {
            points.Add(0);
        }
        Rand();
    }

    // Update is called once per frame
    void Update()
    {
        countText.text = "" + count;
        if (Input.GetMouseButtonDown(0))
        {
            RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero);
            if (hit.collider != null) {
                Transform nowIt = hit.transform;
                for(int i = 0; i < points.Count; i++)
                {
                    if (it[i]==nowIt)Tick(i);
                }
            }  
        }
        Winning();
    }
    void Tick(int i)
    {
        count++;
        if (form[i]==2)
        {
            ji1.Play();
        }
        else
        {
            tu1.Play();
        }
        points[i] = Next(points[i],i);
        animator[i].SetInteger("flag", points[i]);
        if (i%xLine != xLine-1)
        {
            points[i + 1] = Next(points[i+1],i+1);
            animator[i+1].SetInteger("flag", points[i+1]);
        }
        if (i < xLine * yLine-xLine)
        {
            points[i + xLine] = Next(points[i+xLine], i + xLine);
            animator[i+xLine].SetInteger("flag", points[i+xLine]);
        }
        if (i%xLine >0)
        {
            points[i - 1] = Next(points[i-1], i - 1);
            animator[i-1].SetInteger("flag", points[i-1]);
        }
        if (i >xLine-1)
        {
            points[i -xLine] = Next(points[i - xLine], i - xLine);
            animator[i-xLine].SetInteger("flag", points[i-xLine]);
        }

    }
    int Next(int p,int i)
    {
        p++;
        if (p >= form[i]) p = 0;
        return p;
    }
    void Winning()
    {
        flag = true;
        for(int i = 0; i < points.Count; i++)
        {
            if (points[i]<form[i] -1)
            {
                flag=false; break;
            }
        }
        if (flag)
        {
            win.SetActive(flag);
            Data.winCount[SceneManager.GetActiveScene().buildIndex-3]++;
        }
    }
    public void Rand()
    {
        count = 0;
        win.SetActive(false);
        System.Random rd = new System.Random();
        if (SceneManager.GetActiveScene().buildIndex != 8)
        {
            for (int i = 0; i < points.Count - 1; i++)
            {
                int n = rd.Next(0, points.Count);
                points[n] = Next(points[n],n);
                animator[n].SetInteger("flag", points[n]);
            }
        }
        //4x4鸡兔混合
        else
        {
            jt = 32;
            for (int i = 0; i < points.Count; i++)
            {
                form[i] = 2;
                animator[i].SetLayerWeight(1, 0);
                foreach (Transform child in it[i])
                {
                    child.transform.localScale = new Vector3(1,1,1);
                }
                
            }
            int n = rd.Next(1, points.Count-1);
            for (int i = 0; i <n; i++)
            {
                int m = rd.Next(0, points.Count);
                form[m]= 3;
                animator[m].SetLayerWeight(1, 1);
                foreach (Transform child in it[m])
                {
                    child.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
                }
            }
            for(int i = 0; i < 20; i++)
            {
                Tick(rd.Next(0, points.Count));
            }
            //鸡兔同笼
            for (int i = 0; i < it.Count; i++)
            {
                if (form[i] == 3)
                {
                    jt+=2;
                }
            }
            jitu.text = "今有雉兔同笼，上有16头，下有"+ jt+"足，问雉兔各几何？" ;
            count = 0;
        }
    }
}
