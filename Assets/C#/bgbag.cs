using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static Unity.IO.LowLevel.Unsafe.AsyncReadManagerMetrics;

public class bgbag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler

{
    //记录玩家开始拖拽时的位置
    private Vector3 vector;
    //需要移动物品的位置组件
    private RectTransform rectTransform;
    //UI事件管理器
    private EventSystem _EventSystem;
    private GraphicRaycaster gra;
    public List<Collider2D> coll;
    private GameObject nowIt;
    private bool is_put = true;

    private void Awake()
    {
        _EventSystem = FindObjectOfType<EventSystem>();
        gra = FindObjectOfType<GraphicRaycaster>();
        rectTransform = GetComponent<RectTransform>();
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        vector = this.transform.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
          
        this.rectTransform.position = Input.mousePosition;
        if (is_put)
        {
            this.rectTransform.sizeDelta = new Vector2(0.8f * this.rectTransform.rect.width, 0.8f * this.rectTransform.rect.height);
            is_put = false;
        }
    }

    public void OnEndDrag(PointerEventData eventData)

    {
        this.rectTransform.sizeDelta = new Vector2(1.25f * this.rectTransform.rect.width, 1.25f * this.rectTransform.rect.height);
        is_put = true;
        //判断是否拖拽到格子上
        bool isSolt = false;
        bool isColl = false;
        //保存格子的位置
        Vector3 SlotVector = new Vector3();
        //通过定义的读取方法读取鼠标所在位置的UI对象
        var list = GraphicRaycaster(Input.mousePosition);
        foreach (var item in list)
        {
            //检测是否在物品上
            if (item.gameObject.tag == "Item")
            {
                //如果在物品上则执行以下代码
                //---交换位置---//
                this.rectTransform.position = item.gameObject.transform.position;

                item.gameObject.transform.position = vector;
                for(int i=0; i<coll.Count-1; i++)
                {
                    if (this.gameObject.GetComponent<Collider2D>().IsTouching(coll[i]))
                    {
                        isColl = true;
                    }
                }

            }
            //检测是否在格子上
            else if (item.gameObject.tag == "bag")
            {
                //如果在格子上则将isSlot设置为true方便后续代码
                isSolt = true;
                //保存格子位置坐标以便切换位置
                SlotVector = item.gameObject.transform.position;
            }
        }
        //判断是否检测在格子上
        if (isSolt&&!isColl)
        {
            //如果在格子上,则切换到格子上
            this.rectTransform.position = SlotVector;
        }
        else
        {
            //如果不在格子上,则返回原位置
            this.rectTransform.position = vector;
        }
    }
    private void Update()
    {
        if (Input.GetMouseButtonDown(1) && Physics2D.Raycast((Input.mousePosition), Vector2.zero).collider != null)
        {
            nowIt = Physics2D.Raycast((Input.mousePosition), Vector2.zero).collider.gameObject;
            nowIt.transform.rotation *= Quaternion.AngleAxis(90, new Vector3(0, 0, 1));
        }
    }
    private List<RaycastResult> GraphicRaycaster(Vector2 pos)
    {
        var mPointerEventData = new PointerEventData(_EventSystem);
        mPointerEventData.position = pos;
        List<RaycastResult> results = new List<RaycastResult>();
        gra.Raycast(mPointerEventData, results);
        return results;
    }
}