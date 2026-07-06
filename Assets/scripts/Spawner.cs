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

        float scaleDivider = 2f;
        float chanceDivider = 2f;

        List<Cube> clonesList = new List<Cube>();

        for (int i = 0; i < clonesCount; i++)
        {
            Cube clone = Instantiate(parentCube);

            Vector3 newScale = parentCube.transform.localScale / scaleDivider;
            float newChance = parentCube.GetChance() / chanceDivider;
            Color newColor = Random.ColorHSV();

            clone.Setup(newChance, newScale, newColor);

            clonesList.Add(clone);
        }

        return clonesList;
    }
}