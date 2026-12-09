using NUnit.Framework;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public enum EhexDirection {W,E,NE,NW,SE,SW };
public enum EhexState {Idle = 0,Highlight = 1 };
public enum ETileMoveConstrain { ReachAble = 0, UnReachAble = 1 };

public class HexTile : MonoBehaviour
{
    [SerializeField] public AxialHex hex = new AxialHex();
    private TileSO tileType;
    private SpriteRenderer mainSprite;
    private SpriteRenderer overlaySprite;
    private GameObject overlayChild;
    private EhexState state = EhexState.Idle;
    [SerializeField] protected ETileMoveConstrain moveConstrain = ETileMoveConstrain.ReachAble;
    public ETileMoveConstrain MoveConstrain => moveConstrain;




    public void Setup(int q, int r)
    {
        hex.q = q;
        hex.r = r;
    }



    private void Awake()
    {
        mainSprite = this.gameObject.GetComponent<SpriteRenderer>();
        overlayChild = this.gameObject.transform.GetChild(0).gameObject;
        overlaySprite = overlayChild.GetComponent<SpriteRenderer>();
    }
    private void Start()
    {
        overlayChild.SetActive(false);
    }
    private void OnMouseEnter()
    {
        //if(state == EhexState.Idle)
        //{
        //    SetOverlay();
        //}
    }
    private void OnMouseExit()
    {
        //if (state == EhexState.Idle)
        //{
        //    RemoveOverlayColor();
        //}
    }

    public event Action<HexTile> OnClicked;
    private void OnMouseUp()
    {
        OnClicked?.Invoke(this);
    }



    public void ShowOverlay(ESkillTarget TargetType)
    {
        state = EhexState.Highlight;
        overlayChild.SetActive(true);
        overlaySprite.color = TargetType.GetColor();
        TileManager.Instance.OnCancleSelection += RemoveOverlay;
    }
    public void RemoveOverlay()
    {
        state = EhexState.Idle;
        overlayChild.SetActive(false);
        TileManager.Instance.OnCancleSelection -= RemoveOverlay;
    }
    public void SetColor(Color col)
    {
        mainSprite.color = col;
    }
    //public void SetOverlayColor(Color col)
    //{
    //    overlayChild.SetActive(true);
    //    overlaySprite.color = col;
    //}

    //public void PermanentHighlight(ESkillTarget TargetType)
    //{
    //    ShowOverlay(TargetType);
        
    //}
    //public void RemovePermanentHighlight()
    //{
    //    RemoveOverlay();
    //    state = EhexState.Idle;
    //}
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

    public List<AxialHex> GetAllNeighbors()
    {
        List<AxialHex> directionVector = new List<AxialHex>
        {
            new(0,-1),new(+1,-1),
            new(1,0),new(0,1),
            new(-1,1),new(-1,0),

            //       NW(0,-1)  NE(+1,-1)      ภาพเพื่อให้เข้าใจทิศทาง q r ง่ายขึ้น
            //     W(-1,0)   (C)    E(1,0)
            //       SW(-1,1)  SE(0,1)
        };

        List<AxialHex> outNBList = new List<AxialHex>();
        foreach (var item in directionVector)
        {
            outNBList.Add(this + item);
        }
        return outNBList;
    }
}
