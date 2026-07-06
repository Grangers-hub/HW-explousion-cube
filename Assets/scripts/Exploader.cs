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

    public void ExplodeEnvironment(Cube dyingCube)
    {
        Vector3 epicenter = dyingCube.transform.position;

        float scale = dyingCube.transform.localScale.x;
        float multiplier = 1f / scale;

        float finalForce = _explosionForce * multiplier;
        float finalRadius = _explosionRadius * multiplier;

        Collider[] hits = Physics.OverlapSphere(epicenter, finalRadius);

        foreach (Collider hit in hits)
        {
            if (hit.TryGetComponent(out Cube nearbyCube))
            {
                nearbyCube.Explode(finalForce, epicenter, finalRadius);
            }
        }
    }
}