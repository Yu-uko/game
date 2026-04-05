using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class UIchange : MonoBehaviour
{
    public GameObject ui;
    private bool is_move=false;
    public int x = 0;
    public int dir = -1;
    private float start;

    public void hide()
    {
        ui.SetActive(false);
    }
    public void show()
    {
        ui.SetActive(true);
    }
    public void move()
    {
       // ui.Translate(1.5f * Time.deltaTime, 0, 0);
        is_move = !is_move; 
    }
    private void Start()
    {
        start = ui.transform.localPosition.x;

    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            show();
        }
        if (is_move && ui.transform.localPosition.x > start + x)
        {
            ui.transform.localPosition = ui.transform.localPosition + new Vector3(dir, 0, 0) * Time.deltaTime ;
        }
        if (!is_move && ui.transform.localPosition.x < start)
        {
            ui.transform.localPosition = ui.transform.localPosition + new Vector3(-dir, 0, 0) * Time.deltaTime ;
        }
    }
    
}
