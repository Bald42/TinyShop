using System;
using UnityEngine;

public class DelegateDemo : MonoBehaviour
{
    private Action _onBought;

    private void Start()
    {
        _onBought += LogPurchase;
        _onBought += RemoveFromStock;
        _onBought?.Invoke();
    }

    private void LogPurchase()
    {
        Debug.Log("<color=green>LogPurchase</color>");
    }

    private void RemoveFromStock()
    {
        Debug.Log("<color=green>RemoveFromStock</color>");
    }
}