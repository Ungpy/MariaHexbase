using TMPro;
using Unity.VisualScripting;
using UnityEditor.U2D.Animation;
using UnityEngine;
using UnityEngine.EventSystems;

public class MainCharacterUI : MonoBehaviour
{
    [SerializeField] TMP_Text NameTxt;
    [SerializeField] TMP_Text HPTxt;
    [SerializeField] TMP_Text MPTxt;
    [SerializeField] TMP_Text StaminaTxt;
    [SerializeField] TMP_Text MoodTxt;
    [SerializeField] TMP_Text LevelTxt;
    [SerializeField] TMP_Text ExpTxt;
    [SerializeField] TMP_Text STRTxt;
    [SerializeField] TMP_Text INTTxt;
    [SerializeField] TMP_Text DEXTxt;

    [SerializeField] MainCharacter mainCharacter;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //ฟังว่าถ้ามี OnStatsChange มาก็ให้ทำ RefreshText
        mainCharacter.OnStatChange += RefreshText;
        mainCharacter.character.Attr.OnSTRModify += (_) => RefreshText();
        mainCharacter.character.Attr.OnINTModify += (_) => RefreshText();
        mainCharacter.character.Attr.OnDEXModify += (_) => RefreshText();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void Awake()
    {

    }

    private void RefreshText(BaseCharacter charData)
    {
        NameTxt.text = charData.Name;
        HPTxt.text = "Health  " + charData.Health.Current.ToString() + "/" + charData.Health.Max.ToString();
        MPTxt.text = "Mana   " + charData.Mana.Current.ToString() + "/" + charData.Mana.Max.ToString();
        StaminaTxt.text = "Stamina " + charData.Stamina.Current.ToString() + "/" + charData.Stamina.Max.ToString();
        MoodTxt.text = "Mood   " + charData.Mood.Current.ToString() + "/" + charData.Mood.Max.ToString();

        STRTxt.text = "STR: " + charData.Attr.STR;
        INTTxt.text = "INT: " + charData.Attr.INT;
        DEXTxt.text = "DEX: " + charData.Attr.DEX;
        //LevelTxt.text = "Level " + charData.leve
        //ExpTxt.text = "Exp " + charData.Health.Current.ToString();
    }
    private void RefreshText()
    {
        RefreshText(mainCharacter.character);
    }

    public void MyInitialize(BaseCharacter refCharActor)
    {
        //this.characterActor = refCharActor;
        //this.attr = characterActor.GetAttribute();
    }
}
