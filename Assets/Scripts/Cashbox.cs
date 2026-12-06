using System;
using UnityEngine;

public class Cashbox : MonoBehaviour
{
    public event Action<int> OnBought;
    
    private void Start()
    {
        Buy(100);
    }

    private void Buy(int price)
    {
        OnBought?.Invoke(price);
    }
}