using UnityEngine;

public class CharacterTile : HexTile
{
    private CharacterActor characterActor ;
    public CharacterActor CharacterActor { 
        get => characterActor; 
        set { characterActor.transform.position = gameObject.transform.position; } }
    //private Vector2 pivot;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Vector2 tileSize = gameObject.GetComponent<SpriteRenderer>().size;
        //pivot = new Vector2(tileSize.x / 2, tileSize.y * (1 / 4));
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void setup(int q, int r, CharacterActor charActor)
    {
        characterActor = charActor;
        SetCharacterPos();
    }

    public void SetCharacterPos()
    {
        //Instantiate(characterActor.Sprite, gameObject.transform);
        characterActor.transform.position = gameObject.transform.position;
    }
}
