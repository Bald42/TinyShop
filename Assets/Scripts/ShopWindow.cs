using UnityEngine;

public class ShopWindow : MonoBehaviour
{
    [SerializeField] private Cashbox cashbox;

    private void Awake()
    {
        cashbox.OnBought += BoughtHandler;
    }

    private void OnDestroy()
    {
        cashbox.OnBought -= BoughtHandler;
    }

    private void BoughtHandler(int price)
    {
        Debug.Log($"<color=green>Купили за {price}</color>");
    }
}