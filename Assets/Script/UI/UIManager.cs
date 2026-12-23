using System;
using System.Collections;
using System.Collections.Generic;
using Unity.AppUI.UI;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public GameObject itemUI;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //public GameObject EquipmentUI_Prefab;

    private GameObject EquipmentUI;
    private GameObject MainUI;
    private MainCharacter mainCharacter;
    //private readonly List<EMainUI> activeUI = new List<EMainUI>();
    [SerializeField] private GameObject canvasContainer;
    [SerializeField] private List<ST_UIEntry> UIPrefabList;
    private readonly Dictionary<EMainUI, BaseUI> Active_UI = new Dictionary<EMainUI, BaseUI>();
    private readonly Dictionary<EMainUI, BaseUI> PREFAB_DICT = new Dictionary<EMainUI, BaseUI>();

    private bool isitemUI;

    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        foreach (var item in UIPrefabList)
        {
            PREFAB_DICT[item.type] = item.prefab;
            Active_UI[item.type] = Instantiate(item.prefab);
        }
        //mainCharacter.OnStatChange += ;
    }

    //public event Action<BaseCharacter> OnStatsChange;
    //public void StatsChange(BaseCharacter chardata)
    //{
    //    //ถ้ามีฟังก์ชั่นที่ฟังอยู่
    //    if (OnStatsChange != null)
    //    {
    //        OnStatsChange(chardata);
    //    }
    //}

    //public void CreateEquipmentUI(BaseCharacter charData)
    //{
    //    EquipmentUI = Instantiate(EquipmentUI_Prefab);
    //    EquipmentUI.GetComponent<StatusUI>().MyInitialize(charData);
    //}
    //public void DeleteEquipmentUI()
    //{
    //    if (EquipmentUI)
    //    {
    //        Destroy(EquipmentUI);
    //    }
    //}

    public void Toggle_UI(EMainUI EtargetUI, bool active, float fadeoutDuration)
    {

        //if (EtargetUI == EMainUI.None)
        //{
        //    Debug.Log("No target UI");
        //    return;
        //}

        Active_UI[EtargetUI].Toggle_UI(active, fadeoutDuration);

        return;
    }
    


    //public void Toggle_UI(EMainUI EtargetUI, bool active)
    //{
    //    Toggle_UI(EtargetUI, active, 0f);
    //}

    public void AutoToggle_UI(EMainUI EtargetUI)
    {
        bool activeState = Active_UI[EtargetUI].gameObject.activeSelf;
        Toggle_UI(EtargetUI, !activeState, 0f); //ทำตรงข้ามกับสถานะ Active ปัจจุบัน
    }
}

[System.Serializable]
public struct ST_UIEntry
{
    public EMainUI type;
    public BaseUI prefab;
}