using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class anm : MonoBehaviour
{
    private bool is_over = false;
    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if(is_over&& Input.GetMouseButtonDown(0))
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(0);
        }
    }
    private void AnmOver()
    {
        is_over = true;
    }
}
