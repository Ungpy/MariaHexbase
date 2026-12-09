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
            //Debug.Log("Success");
        }
    }
    private void OnMouseEnter()
    {
        //spriteRenderer.color = Color.mistyRose;
    }
    private void OnMouseExit()
    {
        //spriteRenderer.color = Color.white;
    }

    private void OnMouseUp()
    {

    }
}
