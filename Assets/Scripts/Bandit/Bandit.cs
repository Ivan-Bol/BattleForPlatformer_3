using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))] 
public class Bandit : MonoBehaviour
{
    private Rigidbody2D _rigidbody;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        _rigidbody.useAutoMass = true;
        _rigidbody.freezeRotation = true;
    }
}