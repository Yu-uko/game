using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class get_hurt : MonoBehaviour
{
    public Image hpImg;
    public Image hpImg2;
    public Image spImg;
    public Image spImg2;
    public float maxHp=10f;
    public float curHp;
    public float maxSp = 10f;
    public float curSp;
    public float time=0.5f;
    public bool is_bea=false;
    public bool is_sp = true;
    public GameObject die;
    public Text Hp;
    public Animator anm;
    //public Animator animator;

    private Coroutine updataCoroutine;

    private void Start()
    {
        die.SetActive(false);
        curHp = maxHp;
        curSp= maxSp;
        UpdataHealthBar();
        UpdataSPhBar();
    }
    void Update()
    {
       Hp.text=curHp.ToString();
    }
    public void SetHp(float hp)
    {
        curHp = Mathf.Clamp(hp, 0f, maxHp);
        UpdataHealthBar();
        if (curHp <= 0)
        {
            die.SetActive(true);
        }
    }
    public void upHp(float amont)
    {
        SetHp(curHp + amont);
    }
    public void downHp(float amont)
    {
        SetHp(curHp - amont);
        is_bea = true;
        anm.SetTrigger("hit");
    }
    public void SetSp(float sp)
    {
        curSp = Mathf.Clamp(sp, 0f, maxSp);
        UpdataSPhBar();
    }
    public void upSp(float amont)
    {
        if (curSp <= maxSp)
        {
            SetSp(curSp + amont);
        }
        
    }
    public void downSp(float amont)
    {
        if (curSp - amont < 0)
        {
            downHp(amont);
        }
        else
        {
            SetSp(curSp - amont);
        }
    }

    private void UpdataHealthBar()//¿ÛÑªÏÔÊ¾
    {
        hpImg.fillAmount = curHp / maxHp;
        if (updataCoroutine != null)
        {
            StopCoroutine(updataCoroutine);
        }
        updataCoroutine = StartCoroutine(updataHpEffect(hpImg,hpImg2));
    }
    private void UpdataSPhBar()//¿ÛÑªÏÔÊ¾
    {
        spImg.fillAmount = curSp / maxSp;
        if (updataCoroutine != null)
        {
            StopCoroutine(updataCoroutine);
        }
        updataCoroutine = StartCoroutine(updataHpEffect(spImg, spImg2));
    }
    private IEnumerator updataHpEffect(Image p1,Image p2)//ÑªÌõ»º³å
    {
        float eff = p2.fillAmount - p1.fillAmount;
        float elapsedTime=0f;
        while (elapsedTime < time && eff != 0)
        {
            elapsedTime += Time.deltaTime;
            p2.fillAmount = Mathf.Lerp(p1.fillAmount + eff, p1.fillAmount, elapsedTime / time);
            yield return null;
        }
        is_bea = false;
        p2.fillAmount = p1.fillAmount;
    }
}
