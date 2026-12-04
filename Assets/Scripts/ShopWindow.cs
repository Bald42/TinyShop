using UnityEngine;

public class ShopWindow : MonoBehaviour
{
    [SerializeField] private Cashbox cashbox;

    private void Awake()
    {
        cashbox.OnBought += OnBoughtHandler;
    }

    private void OnDestroy()
    {
        cashbox.OnBought -= OnBoughtHandler;
    }

    private void OnBoughtHandler()
    {
        Debug.Log("<color=green>DemoLog</color>");
    }
}