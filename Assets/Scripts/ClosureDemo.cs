using System;
using System.Collections.Generic;
using UnityEngine;

public class ClosureDemo : MonoBehaviour
{
	private void Start()
	{
		DemoView();
	}

	private void DemoView()
	{
		List<Action> actions = new();

		for (int i = 0; i < 3; i++)
		{
			int capturedIndex = i;
			actions.Add(() => Debug.Log(capturedIndex));
		}

		for (int i = 0; i < actions.Count; i++)
		{
			actions[i].Invoke();
		}
	}
}