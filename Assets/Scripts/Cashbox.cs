using System;
using UnityEngine;

public class Cashbox : MonoBehaviour
{
    public event Action OnBought;
    
    private void Start()
    {
        Buy();
    }

    private void Buy()
    {
        OnBought?.Invoke();
    }
}