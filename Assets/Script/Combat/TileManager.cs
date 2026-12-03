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
    public CharacterActor selectedCharacter ;
    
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

                //hex
                //Instantiate(tile, new Vector3(baseWidth * q, 3/4 * baseHeight * r, 0f), Quaternion.identity);
                HexTile tile = Instantiate(prefab_tile, new Vector3(baseWidth * (q + r/2f), ((3f / 4f) * baseHeight * -r) , 0f), Quaternion.identity);
                tile.Setup(q, r);
            }
        }
    }

    private void neighbor()
    {
        
    }

}
