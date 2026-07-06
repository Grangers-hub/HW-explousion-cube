using System;
using UnityEngine;

public class InputReader : MonoBehaviour
{
    private const int InteractButtonIndex = 0;

    public event Action<Vector3> Clicked;

    private void Update()
    {
        if (Input.GetMouseButtonDown(InteractButtonIndex))
        {
            Clicked?.Invoke(Input.mousePosition);
        }
    }
}