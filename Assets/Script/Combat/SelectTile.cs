using Unity.InferenceEngine.Tokenization;
using UnityEngine;

public class SelectTile : MonoBehaviour
{
    SpriteRenderer spriteRenderer;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer)
        {
            Debug.Log("Success");
        }
    }
    private void OnMouseEnter()
    {
        spriteRenderer.color = Color.mistyRose;
        Debug.Log("Mouse Hover");
    }
    private void OnMouseExit()
    {
        spriteRenderer.color = Color.white;
    }

    private void OnMouseUp()
    {
        Instantiate(TileManager.Instance.prefab_characterTile, gameObject.transform.position, Quaternion.identity);
        
    }
}
