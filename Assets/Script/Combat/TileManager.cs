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
    private int mapRadius = 4;
    private float baseWidth;
    private float baseHeight;
    private float tilesize => baseWidth/2;
    private float gap = 0.05f;
    [SerializeField] private List<CharacterActor> characterInBattle;
    [SerializeField] private CharacterActor selectedCharacter ;
    private CharacterTile selectedCharacterTile;

    public CharacterTile SelectedCharacterTile
    {
        get => selectedCharacterTile;
        //ได้รับ input มาให้ว่า CharacterTile พึ่งถูกกด
        //1.ถ้ามีเลือกอยู่แล้วหรือไม่ได้เลือกมาก่อนให้เปลี่ยนเป็นตัวใหม่
        //2.ถ้าเลือกตัวเดิมซ้ำแปลว่าจะยกเลิก
        set {
            //if (selectedCharacterTile == value || value == null)//ถ้าเลือกตัวเดิม หรือ ยกเลิกการเลือก
            //{
            //    //ยกเลิกการเลือก
            //    selectedCharacter = null;
            //    selectedCharacterTile.SetColor(Color.red);
            //    selectedCharacterTile = null;
            //    Debug.Log("CharacterTile cancle Select");
            //}
            //else //ถ้าเลือกตัวใหม่
            //{
            //    if (selectedCharacterTile != null) //ถ้าเคยเลือกไว้แล้ว
            //    {
            //        //ยกเลิกการเลือก
            //        selectedCharacter = null;
            //        selectedCharacterTile.SetColor(Color.red);
            //        selectedCharacterTile = null;
            //    }

            //    //แล้วก็เลือก
            //    selectedCharacterTile = value;
            //    selectedCharacter = selectedCharacterTile.CharacterActor;
            //    selectedCharacterTile.SetColor(Color.azure);
            //    Debug.Log("CharacterTile Selected");

            //}

            if(selectedCharacterTile != null) //เคลียค่าตลอด
            {
                selectedCharacter = null;
                selectedCharacterTile.SetColor(Color.red);
                //selectedCharacterTile = null;
                Debug.Log("CharacterTile cancle Select");
                foreach (var item in tempHL)
                {
                    item.RemoveHighlight();
                }
                tempHL.Clear();
            }

            if (selectedCharacterTile != value && value != null) //อยากเซ็ทค่าเป็นตัวใหม่
            {
                selectedCharacterTile = value;
                selectedCharacter = selectedCharacterTile.CharacterActor;
                selectedCharacterTile.SetColor(Color.azure);
                Debug.Log("CharacterTile Selected");
                HLNB(selectedCharacterTile);
            }
            else
            {
                selectedCharacterTile = null;
            }
            
        }
    }

    [SerializeField] private List<Color> overlayColor;
    public List<Color> OverlayColor => overlayColor;
    //private List<HexTile> TileList = new List<HexTile>();
    private Dictionary<AxialHex, HexTile> TileDict = new Dictionary<AxialHex, HexTile>();

    private List<HexTile> tempHL = new List<HexTile>();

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

        CreateHexTile(mapRadius);

        AssignCharacterToTile();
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

    private void AssignCharacterToTile()
    {
        foreach (CharacterActor target in characterInBattle)
        {
            int qq = 0;
            int rr = 0;

            //จะสุ่มค่าใหม่ถ้า Tile(q,r) ไม่มีจริง หรือ Tile นั้นเป็น Character Tile 
            while (!TileDict.TryGetValue(new(qq, rr), out HexTile tile) || tile is CharacterTile) 
            {
                qq = Random.Range(-mapRadius, mapRadius);
                rr = Random.Range(-mapRadius, mapRadius);
            }
            ToCharacterTile(TileDict[new(qq, rr)], target);
        }

    }
    public void MoveCharacter(HexTile tile)
    {
        ToCharacterTile(tile, selectedCharacter);
        if(SelectedCharacterTile != null)
        {
            ToHexTile(SelectedCharacterTile);
            SelectedCharacterTile = null;
        }
    }
    public void ToCharacterTile(HexTile tile, CharacterActor character)
    {
        int q = tile.hex.q;
        int r = tile.hex.r;

        if (selectedCharacter != null)
        {
            CharacterTile charTile = Instantiate(TileManager.Instance.prefab_characterTile, tile.transform.position, Quaternion.identity);
            charTile.setup(q, r, character);
            Destroy(tile.gameObject);
            TileDict[new(q, r)] = charTile;
            //TileDict.Add(new(q, r), charTile);
        }
        else
        {
            Debug.LogWarning("selectedCharacter is null");
        }
        
    }
    public void ToHexTile(CharacterTile charTile)
    {
        int q = charTile.hex.q;
        int r = charTile.hex.r;

        HexTile tile = Instantiate(TileManager.Instance.prefab_tile, charTile.transform.position, Quaternion.identity);
        tile.Setup(q, r);
        Destroy(charTile.gameObject);
        TileDict[new(q, r)] = tile;
        //TileDict.Add(new(q, r), tile);
    }

    public void HLNB(HexTile hextile)
    {
        foreach (var item in hextile.GetNeighbor())
        {
            Debug.Log(item.q + " " + item.r);
            if (TileDict.ContainsKey(item))
            {
                HexTile targetHextile = TileDict[item];
                targetHextile.PermanentHighlight(overlayColor[3]);
                tempHL.Add(targetHextile);
            }
        }
    }
}
