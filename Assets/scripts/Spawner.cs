using UnityEngine;
using System.Collections.Generic;

public class Spawner : MonoBehaviour
{
    public void DestroyCube(Cube cubeToDestroy)
    {
        Destroy(cubeToDestroy.gameObject);
    }

    public List<Cube> Spawn(Cube parentCube)
    {
        int clonesCount = Random.Range(2, 7);
        int reductionStep = 2;

        List<Cube> clonesList = new List<Cube>();

        for (int i = 0; i < clonesCount; i++)
        {
            Cube clone = Instantiate(parentCube);

            clone.transform.localScale = parentCube.transform.localScale / reductionStep;
            clone.GetComponent<Renderer>().material.color = Random.ColorHSV();
            clone.SetChance(parentCube.GetChance() / reductionStep);
            clonesList.Add(clone);
        }

        return clonesList;
    }
}
