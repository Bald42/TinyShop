using System;
using UnityEngine;

public class DelegateDemo : MonoBehaviour
{
    private const int PRICE = 200;
    private Action _onBought;
    private Func<int, int> _getPriceWithDiscount;

    private void Start()
    {
        // _onBought += LogPurchase;
        // _onBought += RemoveFromStock;
        // _onBought?.Invoke();
        _getPriceWithDiscount = ApplyTenPercentDiscount;
        int result = _getPriceWithDiscount(PRICE);
        Debug.Log($"Цена со скидкой 10%: {result}");
        _getPriceWithDiscount = ApplyNoDiscount;
        result = _getPriceWithDiscount(PRICE);
        Debug.Log($"Цена без скидки: {result}");
        _getPriceWithDiscount = price => price * 5 / 10;
        result = _getPriceWithDiscount(PRICE);
        Debug.Log($"Цена со скидкой 50%: {result}");
        Func<int, int> getPrice = price => price * 5 / 10;
        result = getPrice(100);
        Debug.Log($"Цена со скидкой 50%: {result}");
    }

    private void LogPurchase()
    {
        Debug.Log("<color=green>LogPurchase</color>");
    }

    private void RemoveFromStock()
    {
        Debug.Log("<color=green>RemoveFromStock</color>");
    }

    private int ApplyTenPercentDiscount(int price)
    {
        return Mathf.RoundToInt(price * 0.9f); // реальное округление
        //return price * 9 / 10; рабочий вариант, но для меня не очевидный
        //return (int)(price * 0.9f); хуёвый вариант
    }

    private int ApplyNoDiscount(int price)
    {
        return price;
    }
}