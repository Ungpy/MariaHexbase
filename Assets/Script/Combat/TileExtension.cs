using UnityEngine;

public static class TileExtension
{
    public static HexTile ToHexTile(this CharacterTile charTile)
    {
        //if (charTile != null && TileManager.Instance != null)
        if (charTile != null)
        {
            return TileManager.Instance.ToHexTile(charTile);
        }
        else Debug.LogWarning("Cant call ToHexTile");
        return null;

    }

    public static CharacterTile ToCharacterTile(this HexTile tile, CharacterActor character)
    {
        if (tile != null)
        {
            return TileManager.Instance.ToCharacterTile(tile, character);
        }
        else Debug.LogWarning("Cant call ToCharacterTile");
        return null;
    }
}
