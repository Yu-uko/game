using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Title : MonoBehaviour
{
    public GameObject title1;
    public GameObject title2;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Data.is_over)
        {
            title1.SetActive(false);
            title2.SetActive(true);
        }
        else
        {
            title1.SetActive(true);
            title2.SetActive(false);
        }
    }
}
