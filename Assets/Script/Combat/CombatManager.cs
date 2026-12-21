using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class CombatManager : MonoBehaviour
{
    
    public static CombatManager Instance;
    [SerializeField] private List<CharacterActor> characterInCombat;
    public List<CharacterActor> CharacterInCombat
    {
        get => characterInCombat;
        set { }
    }

    [SerializeField] private SkillSO moveSK;
    [SerializeField] private SkillSO attackSK;

    public SkillSO MoveSK => moveSK;
    public SkillSO AttackSK => attackSK;

    public event Action OnActionEnd;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(this.gameObject);
        }
    }

    private void Start()
    {
    }

    public bool MoveCharacter(CharacterActor charActor, HexTile targetTile)
    {
        if (charActor == null || !Useskill(charActor,moveSK)) return false;

        charActor.StandingTile.ToHexTile();
        targetTile.ToCharacterTile(charActor);
        OnActionEnd?.Invoke();
        return true;
    }

    public bool AttackEnemy(CharacterActor attacker, CharacterActor reciever)
    {
        if (!Useskill(attacker,attackSK)) return false;

        reciever.Character.Health.ModifyValue(-1 * attacker.Character.PAtk);
        attacker.HitTarget(reciever);
        if (reciever.Character.Health.Current <= 0)
        {
            reciever.Died();
        }
        OnActionEnd?.Invoke();
        return true;
        //StartCoroutine(attacker.HitAnimation(reciever));
    }

    public bool Useskill(CharacterActor charActor, SkillSO skill)
    {
        bool passFlag = true;
        //Debug.Log(charActor.Character.AP.Current - skill.Ap);
        //if (charActor.Character.AP.Current <= 0) return false; Debug.Log("No AP");
        if (charActor.Character.AP.Current + skill.Ap < 0) passFlag = false; //เป็นบวก + เพราะใน skill จะตั้งติดลบ
        if (charActor.Character.Health.Current + skill.Health < 1) passFlag = false;
        if (charActor.Character.Mana.Current + skill.Mana < 0) passFlag = false;

        if (passFlag)
        {
            //Debug.Log("passflag true");
            return SpentCost(charActor, skill);
        }
        else
        {
            //Debug.Log("passflag false");
            return false;
        }
        
    }
    public bool SpentCost(CharacterActor charActor, SkillSO skill)
    {
        charActor.Character.AP.ModifyValue(skill.Ap); //เป็นบวก + เพราะใน skill จะตั้งติดลบ
        charActor.Character.Health.ModifyValue(skill.Health);
        charActor.Character.Mana.ModifyValue(skill.Mana);
        return true;
    }

    public void EndTurn() //คำนวณ debuff & เติม AP
    {
        foreach (var character in characterInCombat)
        {
            character.Character.AP.ModifyValue(character.Character.AP.Max);
        }
    }
}

