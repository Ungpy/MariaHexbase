using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class CharacterCombat : MonoBehaviour
{
    [SerializeField] private BaseCharacter character = new BaseCharacter("LOL");
    public BaseCharacter Character => character;
    public CharacterStats Stats => character.Stats;

    public Sprite Sprite => character.Sprite;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private CharacterTile standingTile;
    public CharacterTile StandingTile
    {   get => standingTile;
        set
        {
            standingTile = value;
        }
    }
    [SerializeField] TextMeshPro HP;
    [SerializeField] TextMeshPro ATK;

    private Action unbindAllEvent;
    private void Awake()
    {
        //spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
    }
    void Start()
    {
        Stats.Health.OnCurrentChanged += LamdaInt;
        Stats.AP.OnCurrentChanged += ChangeSpriteTint;

        unbindAllEvent += () => Stats.Health.OnCurrentChanged -= LamdaInt;
        unbindAllEvent += () => Stats.AP.OnCurrentChanged -= ChangeSpriteTint;

        ChangeSpriteTint(character.Stats.AP.Current);
        RefreshText();
        //if (character != null)
        //{
        //    RefreshText();
        //}
    }

    private void LamdaInt(int i)//เอามารับพารามิเตอร์ทิ้ง
    {
        RefreshText();
    }

    public void RefreshText()
    {
        HP.text = Stats.Health.Current.ToString();
        ATK.text = Stats.PAtk.ToString();
    }
    public void ChangeSpriteTint(int ap)
    {
        if (ap > 0)
        {
            spriteRenderer.color = Color.white;
        }
        else if (ap <= 0)
        {
            spriteRenderer.color = Color.gray6;
        }
    }
    // Update is called once per frame
    void Update()
    {

    }

    Coroutine animPlaying;
    public void HitTarget(CharacterCombat target)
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
        unbindAllEvent?.Invoke();
        Destroy(this.gameObject);
    }

    public IEnumerator HitAnimation(CharacterCombat target)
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
