using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public enum EhexDirection {W,E,NE,NW,SE,SW };

public class HexTile : MonoBehaviour
{
    [SerializeField] public AxialHex hex = new AxialHex();
    TileSO tileType;
    
    List<AxialHex> directionVector = new List<AxialHex>
    {
        new(0,-1),new(+1,-1),
        new(1,0),new(0,1),
        new(-1,1),new(-1,0),

        //       NW(0,-1)  NE(+1,-1)      ภาพเพื่อให้เข้าใจทิศทาง q r ง่ายขึ้น
        //     W(-1,0)   (C)    E(1,0)
        //       SW(-1,1)  SE(0,1)
    };

    public void Setup(int q, int r)
    {
        hex.q = q;
        hex.r = r;
    }

    private void Start()
    {
    }


}

[System.Serializable]
public struct AxialHex
{
    // "q + r + s = 0" so "s = -q-r"
    public int q,r;
    private int s => -q-r;


    public AxialHex(int q, int r)
    {
        this.q = q;
        this.r = r;
    }

    public static AxialHex operator +(AxialHex a, AxialHex b)
    {
        return new AxialHex(a.q + b.q, a.r + b.r);
    }

    public AxialHex GetDirection(EhexDirection dir)
    {
        switch (dir)
        {
            case EhexDirection.E:
                return new(0, 1);
            case EhexDirection.W:
                return new(-1, 0);
            case EhexDirection.NE:
                return new(+1, -1);
            case EhexDirection.NW:
                return new(0, -1);
            case EhexDirection.SE:
                return new(0, 1);
            case EhexDirection.SW:
                return new(-1, 1);
            default:
                return new(0, 0);
        }

    }



    public AxialHex GetNeighbor(EhexDirection dir)
    {
        return this + GetDirection(dir);
    }
}
