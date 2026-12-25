using System;
using UnityEngine;

public class UIComponent : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public event Action<UIComponent> OnBeingDestroy;
    private void OnDestroy()
    {
        OnBeingDestroy?.Invoke(this);
    }
}
