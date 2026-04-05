using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class addSub : MonoBehaviour
{
    public static Text sumText;
    private static int sumaddSub;
    public int[] i;
    public Text[] iText;
    private static bool addFlag=false;
    private static List<GameObject> card;
    private static int wincount =0;
    public GameObject gameWin;

    private void Awake()
    {
        card = new List<GameObject>();
    }
    void Start()
    {
        addFlag=false;
        wincount = 0;
        gameWin.SetActive(false);
        sumText = iText[0];
    }

    void Update()
    {
        if (Input.GetMouseButtonUp(0)) { 
            sumText.text = sumaddSub.ToString();
            if (sumaddSub == i[wincount])
            {
                addFlag = true;
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (this.tag == "add")
        {
            card.Add(collision.gameObject);
            sumaddSub += int.Parse(collision.tag);
        }
        if (this.tag == "sub")
        {
            card.Add(collision.gameObject);
            sumaddSub -= int.Parse(collision.tag);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {   
        if (this.tag == "add")
        {
            card.Remove(collision.gameObject);
            sumaddSub -= int.Parse(collision.tag);
        }
        if (this.tag == "sub")
        {
            card.Remove(collision.gameObject);
            sumaddSub += int.Parse(collision.tag);
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if ((this.tag == "add"||this.tag=="sub")&& addFlag)
        {
            while (card.Count > 0)
            {
                card[card.Count-1].gameObject.SetActive(false);
                GiveCard.sub++;
                //card.Remove(collision.gameObject);
            }
            addFlag = false;
            win();
        }
    }
    void win()
    {
        wincount++;
        if(wincount >= i.Length)
        {
            gameWin.SetActive(true);
            wincount=0;
            Data.winCount[SceneManager.GetActiveScene().buildIndex - 4]++;
        }
        iText[wincount].gameObject.SetActive(true);
        sumText = iText[wincount];
        GameObject.Find("game").GetComponent<get_hurt>().upSp(10);

    }
}
