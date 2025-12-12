using UnityEngine;
using System;

public class Attacker : MonoBehaviour
{
    [SerializeField] private float _damage;

    public event Action PersonAttacked;

    public void Attack(IDamageable health)
    {
        PersonAttacked?.Invoke();
        health.TakeDamage(_damage);
    }
}