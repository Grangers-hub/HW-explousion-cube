using System;
using UnityEngine;

public class Raycaster : MonoBehaviour
{
    [SerializeField] private InputReader _inputReader;

    private Camera _camera;

    public event Action<Transform> ObjectHit;

    private void Awake()
    {
        _camera = Camera.main;
    }

    private void OnEnable()
    {
        _inputReader.Clicked += CastRay;
    }

    private void OnDisable()
    {
        _inputReader.Clicked -= CastRay;
    }

    private void CastRay(Vector3 screenPosition)
    {
        Ray ray = _camera.ScreenPointToRay(screenPosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            ObjectHit?.Invoke(hit.transform);
        }
    }
}