using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Unity.IO.LowLevel.Unsafe.AsyncReadManagerMetrics;

public class article : MonoBehaviour
{
    public GameObject a;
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
            if(hit.collider !=null)
            {
                if(hit.collider.gameObject == this.gameObject)a.SetActive(true);         
            }
        }
        if (Input.GetMouseButtonUp(0))
        {
            a.SetActive(false);
        }
    }
}
