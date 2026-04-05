using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class collect : MonoBehaviour
{
    public List<GameObject> win;
    public bool is_end=false;
    public GameObject end;
    public Animator animator;
    // Start is called before the first frame update
    void Start()
    {
        for(int i=0; i < win.Count; i++)
        {
            if (Data.winCount[i] > 0)
            {
                win[i].SetActive(true);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Data.winCount[0]>0&& Data.winCount[3] > 0&& Data.winCount[6] > 0)
        {
            is_end = true;
        }
        if(is_end)
        {
            end.SetActive(true);
            animator.SetBool("is_end", true);
        }
    }
}
