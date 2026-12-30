using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class MainCharacter : MonoBehaviour, IPointerEnterHandler
{
    [SerializeField] BaseCharacter charData = new BaseCharacter(0, "MisaMMM", ClassType.magic, new AttributeV2());
    public BaseCharacter character => charData;

    public event Action<BaseCharacter> OnStatChange;


    private void Start()
    {
        if (OnStatChange != null)
        {
            OnStatChange(charData);
        }

    }

    private void StatsChange()
    {

    }

    public void AddSTR()
    {
        charData.Stats.Attr.Modify(EAttributeV2.STR, 1);
    }
    public void AddINT()
    {
        charData.Stats.Attr.Modify(EAttributeV2.INT, 1);
    }
    public void AddDEX()
    {
        charData.Stats.Attr.Modify(EAttributeV2.DEX, 1);
    }

    //private void OnMouseEnter()
    //{
    //    UIControl.UIController.StatsChange(charData);
    //    Debug.Log("MouseENter");
    //}

    public void OnPointerEnter(PointerEventData eventData)
    {
        
        //UIManager.Instance.StatsChange(charData);
        Debug.Log("MouseENter");
    }

}
