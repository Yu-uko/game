using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class menuBtn : MonoBehaviour
{
    // Start is called before the first frame update
    public void exit()
    {
        for (int i = 0; i < Data.winCount.Length; i++)
        {
            PlayerPrefs.SetInt("c" + i, Data.winCount[i]);
        }
        PlayerPrefs.Save();
        Application.Quit();
    }
    public void Reset()
    {
        slide.count = 0;
        GameObject.Find("Main Camera").GetComponent<slide>().Rand();
    }
    public void ResetSunzi()
    {
        slide.count = 0;
        GameObject.Find("game").GetComponent<light>().Rand();
    }
    public void ResetYanghui()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
