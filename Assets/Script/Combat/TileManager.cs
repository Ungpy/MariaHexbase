using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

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
            if(selectedCharacterTile != null) //เคลียค่าตลอด
            {   ClearCharacterTile();}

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

    private HashSet<AxialHex> GetReachable(AxialHex center, int range)
    {
        HashSet<AxialHex> visited = new HashSet<AxialHex>();
        List<List<AxialHex>> ringTile = new List<List<AxialHex>>();

        visited.Add(center);
        ringTile.Add(new List<AxialHex>{center}); //เริ่มหาจากจุดตั้งต้น

        for(int i = 1; i <= range; i++) //เพิ่มวงค้นหาตามระยะทาง
        {
            Debug.Log("i = " + i);
            ringTile.Add(new List<AxialHex>());
            foreach (var item in ringTile[i-1]) //หาจุดต่อไปที่สามารถไปได้ จากวงที่มีอยู่แล้วชั้นที่แล้ว
            {
                Debug.Log("item " + item.q + " " + item.r);

                List<AxialHex> neighbor = item.GetAllNeighbors();
                foreach (var item2 in neighbor)
                {
                    if (!visited.Contains(item2) && TileDict.TryGetValue(item2, out HexTile targetTile) && targetTile.MoveConstrain != ETileMoveConstrain.UnMoveable)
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
        foreach (CharacterActor target in characterInBattle)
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
    public void MoveCharacter(HexTile tile)
    {
        if (SelectedCharacterTile != null && currentReachable.Contains(tile))
        {
            ToCharacterTile(tile, selectedCharacter);
            if (SelectedCharacterTile != null)
            {
                ToHexTile(SelectedCharacterTile);
                SelectedCharacterTile = null;
            }
        }
    }
    public void ToCharacterTile(HexTile tile, CharacterActor character)
    {
        int q = tile.hex.q;
        int r = tile.hex.r;

        if (character == null)
        {
            Debug.LogWarning("selectedCharacter is null");
            return;
        }

        CharacterTile charTile = Instantiate(TileManager.Instance.prefab_characterTile, tile.transform.position, Quaternion.identity);
        charTile.setup(q, r, character);
        TileDict[new(q, r)] = charTile;
        charTile.OnClicked += HandleTileClick;

        tile.OnClicked -= HandleTileClick;
        Destroy(tile.gameObject);
        return;

    }
    public void ToHexTile(CharacterTile charTile)
    {
        int q = charTile.hex.q;
        int r = charTile.hex.r;

        HexTile tile = Instantiate(TileManager.Instance.prefab_tile, charTile.transform.position, Quaternion.identity);
        tile.Setup(q, r);
        Destroy(charTile.gameObject);
        TileDict[new(q, r)] = tile;
        tile.OnClicked += HandleTileClick;
    }
    public void CreateHexTile(int q, int r)
    {
        //int q = hex.q;
        //int r = hex.r;

        HexTile tile = Instantiate(prefab_tile, new Vector3(baseWidth * (q + r / 2f), ((3f / 4f) * baseHeight * -r), 0f), Quaternion.identity);
        tile.Setup(q, r);
        TileDict.Add(new(q, r), tile);
        tile.OnClicked += HandleTileClick; //----- Event Binding ------ 
    }

    private void HandleTileClick(HexTile tile)
    {
        if(tile is CharacterTile charTile) //เอาคลาสลูกขึ้นก่อนค่อยเป็นคลาสแม่นะจ้ะ เช็คว่าเป็นทีมเราหรือเปล่า
        {
            if(charTile.CharacterActor.Character.Team == 0) //Fix Later (Team Management) สลับตัวเลือก
            {
                SelectedCharacterTile = charTile;
            }
            else if(charTile.CharacterActor.Character.Team != 0 && SelectedCharacterTile != null)
            {
                AttackEnemy(SelectedCharacterTile.CharacterActor, charTile.CharacterActor); //โจมตี
            }
            
        }
        else if(tile is HexTile)
        {
            MoveCharacter(tile);
        }
    }

    private void AttackEnemy(CharacterActor attacker, CharacterActor reciever)
    {
        reciever.Character.Health.ModifyValue( -1 * attacker.Character.PAtk);
        attacker.HitTarget(reciever);
        if (reciever.Character.Health.Current <= 0)
        {
            reciever.Died();
        }
        //StartCoroutine(attacker.HitAnimation(reciever));
    }

    public void HighlightTiles(List<HexTile> hextile)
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
    private void ClearCharacterTile()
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
        currentReachable.Clear();
    }
    private void SelectCharacterTile(CharacterTile value)
    {
        selectedCharacterTile = value;
        selectedCharacter = selectedCharacterTile.CharacterActor;
        selectedCharacterTile.SetColor(Color.azure);
        Debug.Log("CharacterTile Selected");

        //List<HexTile> ReachableTile = new List<HexTile>();
        foreach (var item in GetReachable(selectedCharacterTile.hex, 2))
        {
            Debug.Log("ReachableTile " + item.q + " " + item.r);
            currentReachable.Add(TileDict[item]);
        }
        HighlightTiles(currentReachable);

        //HLNB(selectedCharacterTile);
    }

}
