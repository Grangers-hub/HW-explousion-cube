using System;
using UnityEngine;

public class CubeClicker : MonoBehaviour
{
    [SerializeField] private int _interactButton = 0;

    public event Action InteractButtonPressed;

    private void OnMouseUpAsButton()
    {
            InteractButtonPressed?.Invoke();
    }
}
