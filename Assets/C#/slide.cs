using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Reflection;
using System.Threading;
using TMPro;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class slide : MonoBehaviour
{
    // Start is called before the first frame update
    public List<Transform> it;
    public Dictionary<Vector2,int> point=new();
    public List<Vector2> points;
    Transform nowIt;
    Vector3 mousepos;
    public GameObject win;
    public float fr=2.56f;
    public int xLine = 3;
    public int yLine = 3;
    public float xo = 0;
    public float yo = 0;
    public Text countText;
    public bool flag = false;
    public static int count =0;
    public AudioSource sou;
    //public Transform 
    void Start()
    {
        count = 0;
        win.SetActive(false);
        //初始遍历所有点
        float x = xo, y = yo;
        for (int i = 0; i < xLine * yLine; i++)
        {
            if (x >= fr * xLine+xo)
            {
                x = xo;
                y -= fr;
            }
            point.Add(new Vector2(x, y), 0);
            points.Add(new Vector2(x, y));
            x += fr;
        }
        Rand();
    }

    // Update is called once per frame
    void Update()
    {
        countText.text = ""+count;
        if (Input.GetMouseButtonDown(0))
        {
            RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero);
            if (hit.collider != null)
            {
                nowIt = hit.transform;
                mousepos = Input.mousePosition;
                flag = true;
            }
            else { flag = false; }
         
        }
        if (Input.GetMouseButtonUp(0)&&flag)
        {
            Vector3 pos = Input.mousePosition-mousepos;
            float ax = 0, ay = 0;
            if (pos.x > 0)
            {
                ax = fr;
            }
            else
            {
                ax = -fr;
            }
            if(pos.y > -0.1)
            {
                ay = fr;
            }
            else
            {
                ay = -fr;
            }
            Vector2 movePos = nowIt.position + new Vector3(ax, 0, 0);
            if (CheckPosx(nowIt.position, movePos, fr))
            {
                nowIt.position = movePos;
            }

            movePos = nowIt.position + new Vector3(0, ay, 0);
            if (CheckPosx(nowIt.position, movePos, fr))
            {
                nowIt.position = movePos;
            }
            Winning();
        }
    }
    bool CheckPosx(Vector2 pos,Vector2 movePos,float num)
    {
        //超出范围
        if(movePos.x> fr *(xLine-1)+xo|| movePos.y> yo || movePos.x <xo || movePos.y <(-1)*fr*(yLine-1)+yo)
        {
            return false;
        }
        if (point[movePos]==0)
        {
            sou.Play();
            point[movePos] = point[pos];
            point[pos] = 0;
            count++;
            return true;
        }
        return false; 
    }
    public void Rand()
    {
        win.SetActive(false);
        List<int> sort;
        do { sort = Generate(); }
        while (sort == null);

        for (int i = 0; i < it.Count; i++)
        {
            it[i].position = points[sort[i]];
        }
        point[points[sort[it.Count]]] = 0;
        //遍历棋子
        for (int i = 0; i < it.Count; i++)
        {
            Transform item = it[i];
            Vector2 pos = item.position;
            point[pos] = i + 1;
        }
     
    }
    void Winning()
    {
        bool flag=true;
        if (SceneManager.GetActiveScene().buildIndex!=5)
        {
            for (int i = 0; i < it.Count; i++)
            {
                if (!it[i].position.Equals(points[i]))
                {
                    flag = false; break;
                }
            }
        }
        else
        {//重排九宫格
            flag=false;
            int[] sum = new int[8];
            int[] num = new int[9];
            for(int i=0; i< 9; i++)
            {
                num[i] = point[points[i]];
                if (num[i] == 0)
                {
                    num[i] = 9;
                }
            }
            sum[0] = num[0] + num[1] + num[2];
            sum[1] = num[3] + num[4] + num[5];
            sum[2] = num[6] + num[7] + num[8];
            sum[3] = num[0] + num[3] + num[6];
            sum[4] = num[1] + num[4] + num[7];
            sum[5] = num[2] + num[5] + num[8];
            sum[6] = num[0] + num[4] + num[8];
            sum[7] = num[2] + num[4] + num[6];
            if (sum[0]==15&& sum[1] == 15&& sum[2] == 15 && sum[3] == 15 && sum[4] == 15 && sum[5] == 15 && sum[6]==15)
            {
                flag= true;
            }
        }
        if (flag)
        {
            win.SetActive(flag);
            Data.winCount[SceneManager.GetActiveScene().buildIndex-3]++;
        }
    }
    public List<int> Generate()
    {
        List<int> all = new List<int>();
        List<int> result = new List<int>();
        int nixv = 0;
        System.Random rd =new System.Random();
        for (int i = 0; i < xLine * yLine; i++)
        {
            all.Add(i);
        }

        for (int i = 0; i < xLine * yLine; i++)
        {
            int index = rd.Next(0, all.Count - 1);
            result.Add(all[index]);
            all.RemoveAt(index);
            for(int j=i; j >0; j--)//计算逆序判断是否死局
            {
                if(result[i] < result[j - 1])
                {
                    nixv++;
                }
            }
        }
        if (nixv % 2 != 0) { return null; } 
        return result;
    } 
}
