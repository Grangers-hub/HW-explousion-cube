using System.Runtime.CompilerServices;
using UnityEngine;

public class CubeSplitter : MonoBehaviour
{
    [SerializeField] private CubeClicker _clicker;
    [SerializeField] private float _splitChance = 100f;
    [SerializeField] private float _explosionForce = 500f;
    [SerializeField] private float _explosionRadius = 2f;

    private void OnEnable()
    {
        _clicker.InteractButtonPressed += TrySplit;
    }

    private void OnDisable()
    {
        _clicker.InteractButtonPressed -= TrySplit;
    }

    private void TrySplit()
    {
        float roll = Random.Range(0f, 100f);

        if (roll <= _splitChance)
        {
            Split();
        }

        Destroy(gameObject);
    }

    private void Split()
    {
        int clonesCount = Random.Range(2, 7);
        int reductionStep = 2;

        for (int i = 0; i < clonesCount; i++)
        {
            GameObject clone = Instantiate(gameObject);

            clone.transform.localScale = transform.localScale / reductionStep;
            clone.GetComponent<Renderer>().material.color = Random.ColorHSV();
            clone.GetComponent<CubeSplitter>()._splitChance = _splitChance / reductionStep;
            clone.GetComponent<Rigidbody>().AddExplosionForce(_explosionForce, transform.position, _explosionRadius);
        }
    }
}
