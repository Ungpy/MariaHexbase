using UnityEngine;

public class TileManager : MonoBehaviour
{
    //private float xOffset = 0.9f;
    //private float yOffset = 0.78f;
    //[SerializeField] private float maxCol;
    //[SerializeField] private float maxRow;
    [SerializeField] GameObject basetile;
    private float baseWidth;
    private float baseHeight;
    private float tilesize => baseWidth/2;
    private float gap = 0.05f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        baseWidth = basetile.GetComponent<SpriteRenderer>().size.x;
        baseHeight = basetile.GetComponent<SpriteRenderer>().size.y;

        baseWidth += gap;
        baseHeight += gap;

        CreateHexTile(4);
    }
    void Start()
    {
        //for (int row = 0; row < maxRow; row++)
        //{
        //    //when row increased the start of first tile of row move a little (1/2 of offset)
        //    float rowStartOffset = (row % 2) * (xOffset / 2);
        //    float yPos = row * yOffset;

        //    for (int col = 0; col < maxCol; col++)
        //    {
        //        float xPos = rowStartOffset + (col * xOffset);
        //        Instantiate(basetile, new Vector3(xPos, yPos, 0f), Quaternion.identity);
        //    }
        //}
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
                //Instantiate(basetile, new Vector3(baseWidth * q, 3/4 * baseHeight * r, 0f), Quaternion.identity);
                Instantiate(basetile, new Vector3(baseWidth * (q + r/2f), ((3f / 4f) * baseHeight * -r) , 0f), Quaternion.identity);
            }
        }
    }

    private void neighbor()
    {
        
    }

}
