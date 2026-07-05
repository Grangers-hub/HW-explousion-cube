using UnityEngine;

public class Cube : MonoBehaviour
{
    [SerializeField] private float _splitChance = 100f;

    public float GetChance()
    {
        return _splitChance;
    }

    public void SetChance(float newChance)
    {
        _splitChance = newChance;
    }
}
