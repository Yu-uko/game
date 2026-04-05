using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenesTest : MonoBehaviour
{
   public void Next()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    public void PlayGame()
    {
        SceneManager.MoveGameObjectToScene(Data.Instance.gameObject, SceneManager.GetActiveScene());
        Invoke("Next", 0.5f);
    }
    public void Chenjiu()
    {
        SceneManager.LoadScene(2);
    }
    public void Huarongdao()
    {
        SceneManager.LoadScene(3);
    }
    public void sunzi()
    {
        SceneManager.LoadScene(6);
    }
    public void Xuanguan()
    {
        SceneManager.LoadScene(1);
    }
    public void Yanghui()
    {
        SceneManager.LoadScene(10);
    }
    public void Biaoti()
    {
        SceneManager.MoveGameObjectToScene(Data.Instance.gameObject, SceneManager.GetActiveScene());
        SceneManager.LoadScene(0);
    }
    public void GoToEnd()
    {
        SceneManager.MoveGameObjectToScene(Data.Instance.gameObject, SceneManager.GetActiveScene());
        SceneManager.LoadScene(12);
    }
}
