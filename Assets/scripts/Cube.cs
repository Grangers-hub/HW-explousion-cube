using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Renderer))]

public class Cube : MonoBehaviour
{
    [SerializeField] private float _splitChance = 100f;

    private Rigidbody _rigidbody;
    private Renderer _renderer;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _renderer = GetComponent<Renderer>();
    }

    public float GetChance()
    {
        return _splitChance;
    }

    public void Setup(float newChance, Vector3 newScale, Color newColor)
    {
        _splitChance = newChance;
        transform.localScale = newScale;
        _renderer.material.color = newColor;
    }

    public void Explode(float force, Vector3 epicenter, float radius)
    {
        _rigidbody.AddExplosionForce(force, epicenter, radius);
    }
}