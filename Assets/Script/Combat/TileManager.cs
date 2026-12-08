//using System.Action;
using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class TileManager : MonoBehaviour
{
    public static TileManager Instance;
    [SerializeField] public HexTile prefab_tile;
    [SerializeField] public CharacterTile prefab_characterTile;
    private int mapRadius = 4;
    private float baseWidth;
    private float baseHeight;
    private float tilesize => baseWidth/2;
    private float gap = 0.05f;
    
    //[SerializeField] private CharacterActor selectedCharacter ;
    private CharacterTile selectedCharacterTile;

    public CharacterTile SelectedCharacterTile
    {
        get => selectedCharacterTile;
        //ได้รับ input มาให้ว่า CharacterTile พึ่งถูกกด
        //1.ถ้ามีเลือกอยู่แล้วหรือไม่ได้เลือกมาก่อนให้เปลี่ยนเป็นตัวใหม่
        //2.ถ้าเลือกตัวเดิมซ้ำแปลว่าจะยกเลิก
        set {
            if(selectedCharacterTile != null) //เคลียค่าตลอด
            {   ClearSelectableTile();}

            if (selectedCharacterTile != value && value != null) //อยากเซ็ทค่าเป็นตัวใหม่
            {   SelectCharacterTile(value);}
            else //เคลียค่าตลอด
            {   selectedCharacterTile = null;}
            
        }
    }

    [SerializeField] private List<Color> overlayColor;
    public List<Color> OverlayColor => overlayColor;
    //private List<HexTile> TileList = new List<HexTile>();
    private Dictionary<AxialHex, HexTile> TileDict = new Dictionary<AxialHex, HexTile>();

    private List<HexTile> tempHL = new List<HexTile>();
    private List<HexTile> currentReachable = new List<HexTile>();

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
        //----- Event Binding ------ 
        CombatManager.Instance.OnActionEnd += ClearSelection;

       //--------------------------------------------------

        baseWidth = prefab_tile.GetComponent<SpriteRenderer>().size.x;
        baseHeight = prefab_tile.GetComponent<SpriteRenderer>().size.y;

        baseWidth += gap;
        baseHeight += gap;

        GenerateTile(mapRadius);

        AllCharacterToRandomTile();
    }

    private void GenerateTile(int radius)
    {
        for(int q= -radius; q<=radius; q++)
        {
            //ยังงอยู่เลย TT
            int rMin = Mathf.Max(-radius, -q - radius);
            int rMax = Mathf.Min(radius, -q + radius);
            for (int r = rMin; r <= rMax; r++)
            {
                CreateHexTile(q, r);
            }
        }
    }
    public HashSet<AxialHex> GetReachable(AxialHex center, int range)
    {
        HashSet<AxialHex> visited = new HashSet<AxialHex>();
        List<List<AxialHex>> ringTile = new List<List<AxialHex>>();

        visited.Add(center);
        ringTile.Add(new List<AxialHex>{center}); //เริ่มหาจากจุดตั้งต้น

        for(int i = 1; i <= range; i++) //เพิ่มวงค้นหาตามระยะทาง
        {
            //Debug.Log("i = " + i);
            ringTile.Add(new List<AxialHex>());
            foreach (var item in ringTile[i-1]) //หาจุดต่อไปที่สามารถไปได้ จากวงที่มีอยู่แล้วชั้นที่แล้ว
            {
                //Debug.Log("item " + item.q + " " + item.r);

                List<AxialHex> neighbor = item.GetAllNeighbors();
                foreach (var item2 in neighbor)
                {
                    if (!visited.Contains(item2) && TileDict.TryGetValue(item2, out HexTile targetTile) && targetTile.MoveConstrain != ETileMoveConstrain.UnReachAble)
                    {
                        visited.Add(item2);
                        ringTile[i].Add(item2);
                    }
                }
            }
        }

        return visited;
    }
    private void AllCharacterToRandomTile()
    {
        if(CombatManager.Instance.CharacterInCombat.Count <= 0)
        {
            //Debug.Log("Nocar in combat");
            return;
        }
        foreach (CharacterActor target in CombatManager.Instance.CharacterInCombat)
        {
            int qq = 0;
            int rr = 0;

            //จะสุ่มค่าใหม่ถ้า Tile(q,r) ไม่มีจริง หรือ Tile นั้นเป็น Character Tile 
            while (!TileDict.TryGetValue(new(qq, rr), out HexTile tile) || tile is CharacterTile) 
            {
                qq = Random.Range(-mapRadius, mapRadius+1);
                rr = Random.Range(-mapRadius, mapRadius+1);
            }
            ToCharacterTile(TileDict[new(qq, rr)], target);
        }

    }
    public CharacterTile ToCharacterTile(HexTile tile, CharacterActor character)
    {
        int q = tile.hex.q;
        int r = tile.hex.r;

        CharacterTile charTile = Instantiate(TileManager.Instance.prefab_characterTile, tile.transform.position, Quaternion.identity);
        charTile.setup(q, r, character);

        ReplaceTile(tile, charTile);
        return charTile;

    }
    private void CreateHexTile(int q, int r)
    {
        HexTile tile = Instantiate(prefab_tile, new Vector3(baseWidth * (q + r / 2f), ((3f / 4f) * baseHeight * -r), 0f), Quaternion.identity);
        tile.Setup(q, r);
        TileDict.Add(new(q, r), tile);
        tile.OnClicked += HandleTileClick; //----- Event Binding ------ 
    }
    public HexTile ToHexTile(CharacterTile charTile)
    {
        int q = charTile.hex.q;
        int r = charTile.hex.r;

        HexTile tile = Instantiate(TileManager.Instance.prefab_tile, charTile.transform.position, Quaternion.identity);
        tile.Setup(q, r);

        ReplaceTile(charTile, tile);

        return tile;
        //TileDict[new(q, r)] = tile;
        //tile.OnClicked += HandleTileClick;
    }
    private void ReplaceTile(HexTile tile, HexTile newTile)
    {
        if (tempHL.Contains(tile))
        {
            tempHL.Remove(tile);
            tempHL.Add(newTile);
        }
        if (currentReachable.Contains(tile))
        {
            currentReachable.Remove(tile);
            currentReachable.Add(newTile);
        }

        TileDict[new(tile.hex.q, tile.hex.r)] = newTile;
        tile.OnClicked -= HandleTileClick;
        Destroy(tile.gameObject);

        newTile.OnClicked += HandleTileClick;
    }
    
    private void HandleTileClick(HexTile tile)
    {
        if(tile is CharacterTile charTile) //เอาคลาสลูกขึ้นก่อนค่อยเป็นคลาสแม่นะจ้ะ เช็คว่าเป็นทีมเราหรือเปล่า
        {
            if(charTile.CharacterActor.Character.Team == 0) //Fix Later (Team Management) สลับตัวเลือก || เลือกตัว
            {
                SelectedCharacterTile = charTile;
            }
            else if(charTile.CharacterActor.Character.Team != 0 && SelectedCharacterTile != null && currentReachable.Contains(tile)) //โจมตี
            {
                CombatManager.Instance.AttackEnemy(SelectedCharacterTile.CharacterActor, charTile.CharacterActor);
                //AttackEnemy(SelectedCharacterTile.CharacterActor, charTile.CharacterActor); 
            }
            
        }
        else if(tile is HexTile)
        {
            if (currentReachable.Contains(tile))
            {
                CombatManager.Instance.MoveCharacter(SelectedCharacterTile.CharacterActor, tile);
            }
            
        }
    }
    //public event Action OnActionDone;

    

    private void HighlightTiles(List<HexTile> hextile)
    {
        foreach (var item in hextile)
        {
            //Debug.Log(item.hex.q + " " + item.hex.r);
            if (TileDict.ContainsKey(item.hex))
            {
                HexTile targetHextile = TileDict[item.hex];
                targetHextile.PermanentHighlight(overlayColor[3]);
                tempHL.Add(targetHextile);
            }
        }
    }
    private void ClearSelection() //เอาไว้ฟัง OnActionEnd
    {
        SelectedCharacterTile = null;
    }
    private void ClearSelectableTile()
    {
        selectedCharacterTile.SetColor(Color.red);

        selectedCharacterTile = null;
        //Debug.Log("CharacterTile cancle Select");
        foreach (var item in tempHL)
        {
            if(item != null) item.RemoveHighlight();
        }
        tempHL.Clear();
        currentReachable.Clear();
    }
    private void SelectCharacterTile(CharacterTile value)
    {
        selectedCharacterTile = value;
        selectedCharacterTile.SetColor(Color.azure);
        //Debug.Log("CharacterTile Selected");

        //List<HexTile> ReachableTile = new List<HexTile>();
        foreach (var item in GetReachable(selectedCharacterTile.hex, 2))
        {
            //Debug.Log("ReachableTile " + item.q + " " + item.r);
            currentReachable.Add(TileDict[item]);
        }
        HighlightTiles(currentReachable);

        //HLNB(selectedCharacterTile);
    }
}
