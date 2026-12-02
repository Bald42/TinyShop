using System.Collections.Generic;
using UnityEngine;

public class DictionaryDemo : MonoBehaviour
{
    private Dictionary<string, int> _amountById = new();

    private void Start()
    {
        AddItem("Хлеб");
        AddItem("Хлеб");
        AddItem("Чай");
        RemoveItem("Чай");
        RemoveItem("Хлеб");
        ViewLogs();
    }

    private void AddItem(string key)
    {
        if (_amountById.TryGetValue(key, out int value)) // [learn] value это копия меня надо _amountById[key]
        {
            // _amountById[key]++; // [learn] так делать можно, но это второй поиск по ключу
            // [learn] так делать нельзя, тк сначала присвоится старое значение, а потом оно увеличится
            // _amountById[key] = value++; 
            // _amountById[key] = ++value; // [learn] так делать можно, но value измениться и это плохо читается
            _amountById[key] = value + 1;
        }
        else
        {
            _amountById.Add(key, 1);
        }
    }

    private void RemoveItem(string key)
    {
        if (_amountById.TryGetValue(key, out int currentAmount))
        {
            var newAmount = currentAmount - 1;
            Debug.Log($"<color=green>Удалили {key} осталось {newAmount}</color>");
            if (newAmount <= 0)
            {
                _amountById.Remove(key);
                Debug.Log($"<color=green>Товары закончились</color>");
            }
            else
            {
                _amountById[key] = newAmount;
            }
        }
        else
        {
            Debug.Log($"<color=green>Товаров нет</color>");
        }
    }

    private void ViewLogs()
    {
        foreach (var item in _amountById)
        {
            Debug.Log($"<color=green>Key {item.Key} Value {item.Value}</color>");
        }
    }
}