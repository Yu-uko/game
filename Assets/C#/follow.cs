using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class follow : MonoBehaviour
{
    public GameObject It;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 m_MousePos = new Vector3(Input.mousePosition.x, Input.mousePosition.y, 10);
        Vector3 targetScreenPos = Camera.main.WorldToScreenPoint(It.transform.position);//将屏幕坐标转换成世界坐标
        m_MousePos = new Vector3(Input.mousePosition.x, Input.mousePosition.y, targetScreenPos.z);//鼠标的位置                    
        It.transform.position = Camera.main.ScreenToWorldPoint(m_MousePos);
    }
}
