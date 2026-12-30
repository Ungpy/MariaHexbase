using UnityEngine;

public class CharacterTile : HexTile
{
    [SerializeField] private CharacterCombat characterCombat;
    public CharacterCombat CharacterCombat { 
        get => characterCombat; 
        set {
            characterCombat = value;
            characterCombat.transform.position = gameObject.transform.position; 
        } 
    }
    //private Vector2 pivot;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveConstrain = ETileMoveConstrain.UnReachAble;
        characterCombat.OnDied += DelCharacter;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void DelCharacter()
    {
        characterCombat.OnDied -= DelCharacter;
        TileManager.Instance.ToHexTile(this);
    }

    public void setup(int q, int r, CharacterCombat charActor)
    {
        if(charActor != null)
        {
            CharacterCombat = charActor;
            CharacterCombat.StandingTile = this;
            hex.q = q;
            hex.r = r;
            SetCharacterPos();
        }
        else
        {
            Debug.Log("CharacterTile " + q + "," + r + " setup charActor is null");
        }
    }

    private void SetCharacterPos()
    {
        CharacterCombat.transform.position = gameObject.transform.position;
    }
}
