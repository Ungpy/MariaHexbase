using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class TileManager : MonoBehaviour
{
    public static TileManager Instance;
    //private float xOffset = 0.9f;
    //private float yOffset = 0.78f;
    //[SerializeField] private float maxCol;
    //[SerializeField] private float maxRow;
    [SerializeField] public HexTile prefab_tile;
    [SerializeField] public CharacterTile prefab_characterTile;
    private float baseWidth;
    private float baseHeight;
    private float tilesize => baseWidth/2;
    private float gap = 0.05f;
    [SerializeField] private CharacterActor selectedCharacter ;
    private CharacterTile selectedCharacterTile;

    public CharacterTile SelectedCharacterTile
    {
        get => selectedCharacterTile;
        set {
            selectedCharacterTile = value;
            if (selectedCharacterTile != null)
            {
                selectedCharacter = selectedCharacterTile.CharacterActor;
                selectedCharacterTile.SetColor(Color.azure);
                Debug.Log("CharacterTile Selected");
            }
            else
            {
                selectedCharacter = null;
                Debug.Log("CharacterTile Select fail");
            }
        }
    }

    [SerializeField] private List<Color> overlayColor;
    public List<Color> OverlayColor => overlayColor;
    //private List<HexTile> TileList = new List<HexTile>();
    private Dictionary<AxialHex, HexTile> TileDict = new Dictionary<AxialHex, HexTile>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        if(TileManager.Instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            TileManager.Instance = this;
        }
    }
    void Start()
    {
        baseWidth = prefab_tile.GetComponent<SpriteRenderer>().size.x;
        baseHeight = prefab_tile.GetComponent<SpriteRenderer>().size.y;

        baseWidth += gap;
        baseHeight += gap;

        CreateHexTile(4);

        ToCharacterTile(TileDict[new(0, 0)]);
    }

    private void CreateHexTile(int radius)
    {
        for(int q= -radius; q<=radius; q++)
        {
            //ยังงอยู่เลย TT
            int rMin = Mathf.Max(-radius, -q - radius);
            int rMax = Mathf.Min(radius, -q + radius);
            for (int r = rMin; r <= rMax; r++)
            {

                HexTile tile = Instantiate(prefab_tile, new Vector3(baseWidth * (q + r/2f), ((3f / 4f) * baseHeight * -r) , 0f), Quaternion.identity);
                tile.Setup(q, r);
                //TileList.Add(tile);
                TileDict.Add(new(q, r), tile);
            }
        }
    }

    private void neighbor()
    {
        
    }
    public void MoveCharacter(HexTile tile)
    {
        ToCharacterTile(tile);
        if(SelectedCharacterTile != null)
        {
            ToHexTile(SelectedCharacterTile);
            SelectedCharacterTile = null;
        }
    }
    public void ToCharacterTile(HexTile tile)
    {
        if (selectedCharacter != null)
        {
            CharacterTile charTile = Instantiate(TileManager.Instance.prefab_characterTile, tile.transform.position, Quaternion.identity);
            charTile.setup(tile.hex.q, tile.hex.r, TileManager.Instance.selectedCharacter);
            Destroy(tile.gameObject);
        }
        else
        {
            Debug.LogWarning("selectedCharacter is null");
        }
        
    }
    public void ToHexTile(CharacterTile charTile)
    {
        HexTile tile = Instantiate(TileManager.Instance.prefab_tile, charTile.transform.position, Quaternion.identity);
        tile.Setup(charTile.hex.q, charTile.hex.r);
        Destroy(charTile.gameObject);
    }
}
