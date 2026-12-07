using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

public class CombatManager : MonoBehaviour
{
    
    public static CombatManager Instance;
    List<BaseCharacter> characterInCombat;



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

    public void MoveCharacter(CharacterActor charActor, HexTile targetTile)
    {
        if (charActor == null)
        {
            return;
        }
        charActor.standingTile.ToHexTile();
        targetTile.ToCharacterTile(charActor);
        OnActionEnd?.Invoke();
    }

    public void AttackEnemy(CharacterActor attacker, CharacterActor reciever)
    {
        reciever.Character.Health.ModifyValue(-1 * attacker.Character.PAtk);
        attacker.HitTarget(reciever);
        if (reciever.Character.Health.Current <= 0)
        {
            reciever.Died();
        }
        OnActionEnd?.Invoke();
        //StartCoroutine(attacker.HitAnimation(reciever));
    }
}

