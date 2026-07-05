using UnityEngine;
using System.Collections.Generic;

public class Exploader : MonoBehaviour
{
    [SerializeField] private float _explosionForce = 500f;
    [SerializeField] private float _explosionRadius = 2f;

    public void Explode(Cube parentCube, List<Cube> clonesList)
    {
        foreach (Cube clone in clonesList)
        {
            clone.GetComponent<Rigidbody>().AddExplosionForce(_explosionForce, parentCube.transform.position, _explosionRadius);
        }
    }
}
