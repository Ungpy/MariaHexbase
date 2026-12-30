using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class CombatManager : MonoBehaviour
{
    
    public static CombatManager Instance;
    [SerializeField] private List<CharacterCombat> characterInCombat;
    public List<CharacterCombat> CharacterInCombat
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

    public bool MoveCharacter(CharacterCombat charActor, HexTile targetTile)
    {
        if (charActor == null || !Useskill(charActor,moveSK)) return false;

        charActor.StandingTile.ToHexTile();
        targetTile.ToCharacterTile(charActor);
        OnActionEnd?.Invoke();
        return true;
    }

    public bool AttackEnemy(CharacterCombat attacker, CharacterCombat reciever)
    {
        if (!Useskill(attacker,attackSK)) return false;

        reciever.Stats.Health.ModifyValue(-1 * attacker.Stats.PAtk);
        attacker.HitTarget(reciever);
        if (reciever.Stats.Health.Current <= 0)
        {
            reciever.Died();
        }
        OnActionEnd?.Invoke();
        return true;
        //StartCoroutine(attacker.HitAnimation(reciever));
    }

    public bool Useskill(CharacterCombat charActor, SkillSO skill)
    {
        bool passFlag = true;
        //Debug.Log(charActor.Character.AP.Current - skill.Ap);
        //if (charActor.Character.AP.Current <= 0) return false; Debug.Log("No AP");
        if (charActor.Stats.AP.Current + skill.Ap < 0) passFlag = false; //เป็นบวก + เพราะใน skill จะตั้งติดลบ
        if (charActor.Stats.Health.Current + skill.Health < 1) passFlag = false;
        if (charActor.Stats.Mana.Current + skill.Mana < 0) passFlag = false;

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
    public bool SpentCost(CharacterCombat charActor, SkillSO skill)
    {
        charActor.Stats.AP.ModifyValue(skill.Ap); //เป็นบวก + เพราะใน skill จะตั้งติดลบ
        charActor.Stats.Health.ModifyValue(skill.Health);
        charActor.Stats.Mana.ModifyValue(skill.Mana);
        return true;
    }

    public void EndTurn() //คำนวณ debuff & เติม AP
    {
        foreach (var character in characterInCombat)
        {
            character.Stats.AP.ModifyValue(character.Stats.AP.Max);
        }
    }
}

