using System.Collections;
using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class dragonet : MonoBehaviour
{
    Vector3 mouseSToW;
    GameObject nowIt;
    bool flag;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 m_MousePos = new Vector3(Input.mousePosition.x, Input.mousePosition.y, 10);
        if (Input.GetMouseButtonDown(0))
        {
            RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero);
            if (hit.collider != null)
            {
                nowIt = hit.collider.gameObject;
                flag = true;
            }
        }
        if (flag && nowIt.tag != "add" && nowIt.tag != "sub")
        {
            Vector3 targetScreenPos = Camera.main.WorldToScreenPoint(nowIt.transform.position);//将屏幕坐标转换成世界坐标
            m_MousePos = new Vector3(Input.mousePosition.x, Input.mousePosition.y, targetScreenPos.z);//鼠标的位置                    
            nowIt.transform.position = Camera.main.ScreenToWorldPoint(m_MousePos);
        }
        //右键旋转
        if (Input.GetMouseButtonDown(1) && Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero).collider != null)
        {
            nowIt = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero).collider.gameObject;
            nowIt.transform.rotation *= Quaternion.AngleAxis(90, new Vector3(0, 0, 1));
        }
        if (Input.GetMouseButtonUp(0))
        {
            flag = false;
        }

    }
    //位置重置
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "die")
        {
            transform.position = new Vector3(0, 15, 0);
        }
    }
}
