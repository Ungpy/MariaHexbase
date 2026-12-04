using UnityEngine;

public class CharacterTile : HexTile
{
    [SerializeField] private CharacterActor characterActor ;
    public CharacterActor CharacterActor { 
        get => characterActor; 
        set {
            characterActor = value;
            characterActor.transform.position = gameObject.transform.position; 
        } 
    }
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
        if(charActor != null)
        {
            characterActor = charActor;
            hex.q = q;
            hex.r = r;
            SetCharacterPos();
        }
        else
        {
            Debug.Log("CharacterTile " + q + "," + r + " setup charActor is null");
        }
    }
    private void OnMouseUp()
    {
        Debug.Log("CharacterTile Select...");
        TileManager.Instance.SelectedCharacterTile = this;
        //Instantiate(TileManager.Instance.prefab_characterTile);
    }

    private void SetCharacterPos()
    {
        //Instantiate(characterActor.Sprite, gameObject.transform);
        characterActor.transform.position = gameObject.transform.position;
    }
}
