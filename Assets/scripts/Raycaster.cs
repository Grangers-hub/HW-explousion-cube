using System;
using UnityEngine;

public class Raycaster : MonoBehaviour
{
    [SerializeField] private InputReader _inputReader;

    public event Action<Transform> ObjectHit;

    private void OnEnable()
    {
        _inputReader.Clicked += CastRay;
    }

    private void OnDisable()
    {
        _inputReader.Clicked -= CastRay;
    }

    private void CastRay()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            ObjectHit?.Invoke(hit.transform);
        }
    }
}
