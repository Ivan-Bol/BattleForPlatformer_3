using UnityEngine;

public class Kit : Item
{
    [SerializeField] private float _healingCount;

    public float HealingCount => _healingCount;
}