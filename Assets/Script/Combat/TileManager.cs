//using System.Action;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEditor.Progress;
using Random = UnityEngine.Random;

public class TileManager : MonoBehaviour
{
    public static TileManager Instance;
    [SerializeField] public GameObject CombatElementContainer;
    [SerializeField] public HexTile prefab_tile;
    [SerializeField] private SpriteRenderer TileSpriteBase;
    [SerializeField] public CharacterTile prefab_characterTile;
    [SerializeField] private int mapRadius = 4;
    private float baseWidth;
    private float baseHeight;
    //private float tilesize => baseWidth/2;
    private float gap = 0.01f;
    
    //[SerializeField] private CharacterCombat selectedCharacter ;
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
            {   SetSelectedCharacterTile(value);}
            else //เคลียค่าตลอด
            {   selectedCharacterTile = null;}
            
        }
    }

    [SerializeField] private List<Color> overlayColor;
    public List<Color> OverlayColor => overlayColor;
    private Dictionary<AxialHex, HexTile> TileDict = new Dictionary<AxialHex, HexTile>();

    //private List<HexTile> tempHL = new List<HexTile>();
    private List<HexTile> walkAbleTile = new List<HexTile>();
    private List<HexTile> skillReachableTile = new List<HexTile>();

    public event Action OnCancleSelection;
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

        //baseWidth = prefab_tile.transform.GetChild(1).GetComponent<SpriteRenderer>().size.x;
        //baseHeight = prefab_tile.transform.GetChild(1).GetComponent<SpriteRenderer>().size.y;
        baseWidth = TileSpriteBase.size.x;
        baseHeight = TileSpriteBase.size.y;
        

        baseWidth += gap;
        baseHeight += gap;

        GenerateTile(mapRadius);

        AllCharacterToRandomTile();
    }

    bool mouseHold = false;
    Vector2 lastMousePos = new Vector3();
    private void Update()
    {
        if (Mouse.current == null)
        {
            return;
        }
        else
        {
            float middleMouseY = Mouse.current.scroll.ReadValue().y;
            float containerScale = CombatElementContainer.transform.localScale.x;
            if (middleMouseY > 0f)
            {
                containerScale += 0.1f;

            }
            else if (middleMouseY < 0f)
            {
                containerScale -= 0.1f;
            }
            CombatElementContainer.transform.localScale = new Vector3(containerScale, containerScale, containerScale);
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            mouseHold = true;
            lastMousePos = Mouse.current.position.ReadValue();
        }
        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            mouseHold = false;
        }
        if (mouseHold)
        {
            Vector2 different = (Mouse.current.position.ReadValue() - lastMousePos) * 0.01f; // * 0.01f เพราะเมาส์อิงตำแหน่งจอ แต่ gameObject ไม่ใช่

            Vector2 pos = CombatElementContainer.transform.position;
            pos = pos + different;
            CombatElementContainer.transform.position = pos;

            lastMousePos = Mouse.current.position.ReadValue();
        }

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

    public HashSet<AxialHex> GetSelectableTarget(AxialHex center, SkillSO skill) //ไม่เหมือนกับกับอันหลักตรงที่ว่าอันนี้ไม่สนใจสิ่งกีดขวาง
    {
        HashSet<AxialHex> target = new HashSet<AxialHex>();
        HashSet<AxialHex> visited = new HashSet<AxialHex>();
        List<List<AxialHex>> ringTile = new List<List<AxialHex>>();

        if (skill.TargetType == ESkillTarget.none)
        {
            return visited;
        }

        visited.Add(center);

        if (skill.TargetType == ESkillTarget.self)
        {
            return visited;
        }

        ringTile.Add(new List<AxialHex> { center }); //เริ่มหาจากจุดตั้งต้น

        for (int i = 1; i <= skill.Range; i++) //เพิ่มวงค้นหาตามระยะทาง
        {
            //Debug.Log("loop " + i);
            ringTile.Add(new List<AxialHex>());
            foreach (var item in ringTile[i - 1]) //หาจุดต่อไปที่สามารถไปได้ จากวงที่มีอยู่จากรอบชั้นที่แล้ว
            {
                List<AxialHex> neighbor = item.GetAllNeighbors();
                foreach (var item2 in neighbor)
                {
                    if (!visited.Contains(item2) && TileDict.TryGetValue(item2, out HexTile targetTile))
                    {
                        bool Istarget = false;
                        switch (skill.TargetType)
                        {
                            //case ESkillTarget.none:
                            //    Istarget = false;
                            //    break;
                            case ESkillTarget.ally:
                                if(targetTile is CharacterTile charTile && charTile.CharacterCombat.Character.Team == 0) Istarget = true;
                                break;
                            case ESkillTarget.enemy:
                                if (targetTile is CharacterTile charTile2 && charTile2.CharacterCombat.Character.Team != 0)
                                {
                                    //Debug.Log("Found Enemy");
                                    Istarget = true;
                                }
                                break;
                            //case ESkillTarget.self:
                            //    if (targetTile is CharacterTile charTile && charTile.CharacterCombat.Character.Team == 0) Istarget = true;
                            //    break;
                            case ESkillTarget.tile:
                                Istarget = true;
                                break;
                        }

                        if (Istarget)
                        {
                            target.Add(item2);
                        }
                        visited.Add(item2); //Tile สำหรับส่งออกทั้งหมด
                        ringTile[i].Add(item2); //แยกแต่ละชั้นว่ามี Tile ไหนบ้าง เอาไว้สำหรับการวนรอบถัดไปจะได้ไม่ต้องมาหาซ้ำ
                    }
                }
            }
        }

        return target;
    }

    private void AllCharacterToRandomTile()
    {
        if(CombatManager.Instance.CharacterInCombat.Count <= 0)
        {
            //Debug.Log("Nocar in combat");
            return;
        }
        foreach (CharacterCombat target in CombatManager.Instance.CharacterInCombat)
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
    public CharacterTile ToCharacterTile(HexTile tile, CharacterCombat character)
    {
        int q = tile.hex.q;
        int r = tile.hex.r;

        CharacterTile charTile = Instantiate(TileManager.Instance.prefab_characterTile, tile.transform.position, Quaternion.identity, CombatElementContainer.gameObject.transform);
        //charTile.transform.parent = CombatElementContainer.gameObject.transform;
        charTile.setup(q, r, character);

        ReplaceTile(tile, charTile);
        return charTile;

    }
    private void CreateHexTile(int q, int r)
    {
        HexTile tile = Instantiate(prefab_tile, new Vector3(baseWidth * (q + r / 2f), ((3f / 4f) * baseHeight * -r) * prefab_tile.transform.localScale.y , 0f), Quaternion.identity, CombatElementContainer.gameObject.transform);
        //tile.transform.parent = CombatElementContainer.gameObject.transform;
        tile.Setup(q, r);

        TileDict.Add(new(q, r), tile);
        tile.OnClicked += HandleTileClick; //----- Event Binding ------ 
    }
    public HexTile ToHexTile(CharacterTile charTile)
    {
        int q = charTile.hex.q;
        int r = charTile.hex.r;

        HexTile tile = Instantiate(TileManager.Instance.prefab_tile, charTile.transform.position, Quaternion.identity, CombatElementContainer.gameObject.transform);
        //tile.transform.parent = CombatElementContainer.gameObject.transform;
        tile.Setup(q, r);

        ReplaceTile(charTile, tile);

        return tile;
        //TileDict[new(q, r)] = tile;
        //tile.OnClicked += HandleTileClick;
    }
    private void ReplaceTile(HexTile tile, HexTile newTile)
    {
        //if (tempHL.Contains(tile))
        //{
        //    tempHL.Remove(tile);
        //    tempHL.Add(newTile);
        //}
        if (walkAbleTile.Contains(tile))
        {
            walkAbleTile.Remove(tile);
            walkAbleTile.Add(newTile);
        }
        if (skillReachableTile.Contains(tile))
        {
            skillReachableTile.Remove(tile);
            skillReachableTile.Add(newTile);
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
            if (charTile == SelectedCharacterTile) //ยกเลิกการเลือก
            {
                SelectedCharacterTile = null;
            }
            else if(charTile.CharacterCombat.Character.Team == 0) //Fix Later (Team Management) สลับตัวเลือก || เลือกตัว 
            {
                SelectedCharacterTile = charTile;
            }
            else if(charTile.CharacterCombat.Character.Team != 0 && SelectedCharacterTile != null && skillReachableTile.Contains(tile)) //โจมตี
            {
                CombatManager.Instance.AttackEnemy(SelectedCharacterTile.CharacterCombat, charTile.CharacterCombat);
                //AttackEnemy(SelectedCharacterTile.CharacterCombat, charTile.CharacterCombat); 
            }
            

        }
        else if(tile is HexTile)
        {
            if (walkAbleTile.Contains(tile)) //คลืก tile ที่เดินไปได้
            {
                CombatManager.Instance.MoveCharacter(SelectedCharacterTile.CharacterCombat, tile);
            }
            //else //ยกเลิกการเลือก
            //{
            //    SelectedCharacterTile = null;
            //}
            
        }
    }
    //public event Action OnActionDone;

    

    private void HighlightTiles(List<HexTile> hextileList, ESkillTarget targetType)
    {
        foreach (var item in hextileList)
        {
            if (TileDict.ContainsKey(item.hex))
            {
                HexTile targetHextile = TileDict[item.hex];
                targetHextile.ShowOverlay(targetType);
            }
        }
    }
    private void HighlightTiles(List<HexTile> hextileList, ESkillTarget tileRole, bool onlyCharacterTile)
    {
        if (onlyCharacterTile)
        {
            foreach (var item in hextileList)
            {
                if (TileDict.ContainsKey(item.hex))
                {
                    HexTile targetHextile = TileDict[item.hex];
                    if(targetHextile is CharacterTile)
                    {
                        targetHextile.ShowOverlay(tileRole);
                    }
                }

            }
        }
        else
        {
            HighlightTiles(hextileList, tileRole);
        }
        
    }
    private void ClearSelection() //เอาไว้ฟัง OnActionEnd
    {
        SelectedCharacterTile = null;
    }
    private void ClearSelectableTile() //อันบนจะเรียกผ่านการเปลี่ยนตัวแปร SelectedCharacterTile
    {
        //selectedCharacterTile.SetColor(Color.darkCyan);

        selectedCharacterTile = null;

        walkAbleTile.Clear();
        skillReachableTile.Clear();
        OnCancleSelection?.Invoke();
    }
    private void SetSelectedCharacterTile(CharacterTile charTile)
    {
        selectedCharacterTile = charTile;
        //selectedCharacterTile.SetColor(Color.azure);

        foreach (var item in GetReachable(selectedCharacterTile.hex, 2))
        {
            walkAbleTile.Add(TileDict[item]);
        }

        foreach (var item in GetSelectableTarget(selectedCharacterTile.hex, CombatManager.Instance.AttackSK))
        {
            skillReachableTile.Add(TileDict[item]);
        }

        if (selectedCharacterTile.CharacterCombat.Stats.AP.Current > 0)
        {
            HighlightTiles(walkAbleTile, ESkillTarget.tile);
            HighlightTiles(skillReachableTile, ESkillTarget.enemy);
        }

        


    }
}
