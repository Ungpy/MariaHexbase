using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class CharacterActor : MonoBehaviour
{
    [SerializeField] private BaseCharacter character = new BaseCharacter("LOL");
    public BaseCharacter Character => character;
    public Sprite Sprite => character.Sprite;
    public CharacterTile standingTile;
    public CharacterTile StandingTile
    {   get => standingTile;
        set
        {
            standingTile = value;
        }
    }
    [SerializeField] TextMeshPro HP;
    [SerializeField] TextMeshPro ATK;
    void Start()
    {
        character.Health.OnCurrentChanged += RefreshText;
        RefreshText();
        //if (character != null)
        //{
        //    RefreshText();
        //}
    }

    public void RefreshText()
    {
        HP.text = character.Health.Current.ToString();
        ATK.text = character.PAtk.ToString();
    }
    // Update is called once per frame
    void Update()
    {

    }

    Coroutine animPlaying;
    //public Vector3 tilePos = new Vector3();
    public void HitTarget(CharacterActor target)
    {
        if(animPlaying != null)
        {
            StopCoroutine(animPlaying);
            this.gameObject.transform.position = standingTile.transform.position;
        }
        animPlaying = StartCoroutine(HitAnimation(target));
    }
    public event Action OnDied; 
    public void Died()
    {
        OnDied?.Invoke();
        Destroy(this.gameObject);
    }

    public IEnumerator HitAnimation(CharacterActor target)
    {

        float elapsed = 0f;
        float duration = 0.2f;
        //tilePos = this.gameObject.transform.position;
        Vector3 targetPos = target.transform.position;
        Vector3 startPos = standingTile.transform.position;

        while (elapsed <= duration)//ไป
        {
            elapsed += Time.deltaTime;
            Vector3 newPos = Vector3.Lerp(startPos, targetPos, elapsed / duration);
            this.gameObject.transform.position = newPos;
            yield return null;
        }

        elapsed = 0f;
        while (elapsed <= duration)//กลับ
        {
            elapsed += Time.deltaTime;
            Vector3 newPos = Vector3.Lerp(targetPos, startPos, elapsed / duration);
            this.gameObject.transform.position = newPos;
            yield return null;
        }

    }
}
