using UnityEngine;
using System.Collections.Generic;

public class Exploader : MonoBehaviour
{
    [SerializeField] private float _explosionForce = 500f;
    [SerializeField] private float _explosionRadius = 2f;

    public void Explode(Cube parentCube, List<Cube> clonesList)
    {
        Vector3 epicenter = parentCube.transform.position;

        foreach (Cube clone in clonesList)
        {
            clone.Explode(_explosionForce, epicenter, _explosionRadius);
        }
    }
}