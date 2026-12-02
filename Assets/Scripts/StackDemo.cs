using System.Collections.Generic;
using UnityEngine;

public class StackDemo : MonoBehaviour
{
    private Stack<string> _windows = new ();

    private void Awake()
    {
        OpenDemoWindows();
        CloseTopWindow();
        ShowTopWindow();
        CloseTopWindow();
        CloseTopWindow();
        CloseTopWindow();
        CloseTopWindow();
    }

    private void OpenDemoWindows()
    {
        OpenWindow("Магазин");
        OpenWindow("Полка");
        OpenWindow("Раздел полки");
        OpenWindow("Товар");
    }

    private void OpenWindow(string windowName)
    {
        _windows.Push(windowName);
    }

    private void CloseTopWindow()
    {
        if (_windows.TryPop(out string windowName))
        {
            Debug.Log($"<color=green>Закрыто верхнее окно {windowName}</color>");
        }
        else
        {
            Debug.Log($"<color=green>Закрывать нечего, стопка пуста</color>");
        }
    }
    
    private void ShowTopWindow()
    {
        if (_windows.TryPeek(out string windowName))
        {
            Debug.Log($"<color=green>Верхнее окно {windowName}</color>");
        }
        else
        {
            Debug.Log($"<color=green>Смотреть не на что, стопка пуста</color>");
        }
    }
}