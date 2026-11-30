using System.Collections.Generic;
using UnityEngine;

public class QueueDemo : MonoBehaviour
{
    private Queue<string> _customers = new();

    private void Start()
    {
        AddToQueue("Таня");
        AddToQueue("Саша");
        AddToQueue("Женя");
        ServeNextCustomer();
        LogNextCustomer();
        ServeNextCustomer();
        ServeNextCustomer();
        ServeNextCustomer();
    }

    private void AddToQueue(string customerName)
    {
        _customers.Enqueue(customerName);
    }

    private void ServeNextCustomer()
    {
        if (_customers.TryDequeue(out string customerName))
        {
            Debug.Log($"Обслужили {customerName}");
        }
        else
        {
            Debug.Log("Очередь пуста");
        }
    }

    private void LogNextCustomer()
    {
        if (_customers.TryPeek(out string customerName))
        {
            Debug.Log($"Следующий {customerName}");
        }
        else
        {
            Debug.Log("Очередь пуста");
        }
    }
}