using Fungus;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GiveCard : MonoBehaviour
{
    public List<GameObject> card;
    private GameObject c;
    public Text t;
    private int i;
    private int count;
    private int startCount;
    public static int sub;
    public GameObject cardCount;
    public int cardTop=1;
    // Start is called before the first frame update
    void Start()
    {
        i=card.Count;
        sub = 0;
        if (cardCount != null)
        {
            startCount = cardCount.transform.childCount;
            if (SceneManager.GetActiveScene().buildIndex == 10)
            {
                sub++;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (cardCount!=null)
        {
            count = cardCount.transform.childCount;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (this.tag == "ad")
        {
            collision.gameObject.SetActive(false);
            GameObject.Find("game").GetComponent<get_hurt>().upSp(5);
            sub++;
        }
    }
    public void Card()
    {
        if (count<cardTop+ startCount + sub)
        {
            System.Random rd = new System.Random();
            int index = rd.Next(0, i);
            c = Instantiate(card[index]);//复制
            c.transform.SetParent(cardCount.transform);//设定在父物体之下
            c.SetActive(true);
            GameObject.Find("game").GetComponent<get_hurt>().downSp(10);

        }
        else
        {
            t.text = "卡牌上限为5";
            Invoke("TextNull",2);
        }
    }
    private void TextNull()
    {
        t.text = "";
    }
    public void GiveOne()
    {
        if (count < 1 + startCount + sub)
        {
            c = Instantiate(card[0]);
            c.transform.SetParent(cardCount.transform);
            c.SetActive(true);
            GameObject.Find("game").GetComponent<get_hurt>().downSp(15);

        }
        else
        {
            t.text = "卡牌上限为5";
            Invoke("TextNull", 2);
        }
    }
}
