using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public static class TileExtension
{
    public static Color GetColor(this ESkillTarget skillTarget)
    {
        
        switch (skillTarget)
        {
            case ESkillTarget.self:
                return TileManager.Instance.OverlayColor[3];
            case ESkillTarget.ally:
                return TileManager.Instance.OverlayColor[3];
            case ESkillTarget.enemy:
                return TileManager.Instance.OverlayColor[2];
            case ESkillTarget.tile:
                return TileManager.Instance.OverlayColor[1];
            default:
                return Color.red;
        }
    }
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

    public static CharacterTile ToCharacterTile(this HexTile tile, CharacterCombat character)
    {
        if (tile != null)
        {
            return TileManager.Instance.ToCharacterTile(tile, character);
        }
        else Debug.LogWarning("Cant call ToCharacterTile");
        return null;
    }
}
