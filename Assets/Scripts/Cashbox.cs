using System;
using UnityEngine;
using UnityEngine.Events;

public class Cashbox : MonoBehaviour
{
    public event Action<int> OnBought;
    [SerializeField] private UnityEvent boughtUnityEvent;
    
    private void Start()
    {
        Buy(100);
    }

    private void Buy(int price)
    {
        OnBought?.Invoke(price);
        boughtUnityEvent.Invoke();
    }
}