using UnityEngine;
using System.Collections.Generic; 
using System;

public class CubeClickHandler : MonoBehaviour
{
    [SerializeField] private Raycaster _raycaster;
    [SerializeField] private Spawner _spawner;
    [SerializeField] private Exploader _exploader;

    private void OnEnable()
    {
        _raycaster.ObjectHit += ProcessHit;
    }

    private void OnDisable()
    {
        _raycaster.ObjectHit -= ProcessHit;
    }

    private void ProcessHit(Transform hitTransform)
    {
        if (hitTransform.TryGetComponent(out Cube cube))
        {
            float roll = UnityEngine.Random.Range(0f, 100f);

            if (roll <= cube.GetChance())
            {
                List<Cube> newClones = _spawner.Spawn(cube);
                _exploader.Explode(cube, newClones);
            }
            else
            {
                _exploader.ExplodeEnvironment(cube);
            }

            _spawner.DestroyCube(cube);
        }
    }
}
