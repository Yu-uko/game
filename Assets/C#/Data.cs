using Fungus;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Data : MonoBehaviour
{
    public static int[] winCount = new int[8];
    public static bool is_end = false;
    public static bool is_over = false;
    public static Data Instance;
    public static bool is_load=false;
    // Start is called before the first frame update
    void Start()
    {
        if (!is_load)
        {
            for (int i = 0; i < winCount.Length; i++)
            {

                winCount[i] = PlayerPrefs.GetInt("c" + i, 0);

            }
            is_load = true;
        }
    }
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
