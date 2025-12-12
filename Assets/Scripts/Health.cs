using UnityEngine;
using System;

public class Health : MonoBehaviour, IDamageable, IHealable
{
    [SerializeField] private float _maxValue;

    private bool _isDie;

    public float CurrentValue { get; private set; }

    public event Action PersonHited;
    public event Action PersonDied;
    public event Action ValueChanged;

    public float MaxValue => _maxValue;

    private void Awake()
    {
        CurrentValue = _maxValue;
        _isDie = false;
    }

    public void TakeDamage(float damage)
    {
        if (_isDie == false)
        {
            CurrentValue = Math.Clamp(CurrentValue - Mathf.Abs(damage), 0, _maxValue);
            
            if (CurrentValue == 0)
            {
                _isDie = true;
                PersonDied?.Invoke();
            }
            else
            {
                PersonHited?.Invoke();
            }

            ValueChanged?.Invoke();
        }
    }

    public void Heal(float healCount)
    {
        if (_isDie == false && CurrentValue != _maxValue)
        {
            CurrentValue = Math.Clamp(CurrentValue + Mathf.Abs(healCount), 0, _maxValue);
            ValueChanged?.Invoke();
        }
    }
}