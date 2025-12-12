using System;
using UnityEngine;

public class InputReader : MonoBehaviour
{
    private const KeyCode LeftKey = KeyCode.LeftArrow;
    private const KeyCode RightKey = KeyCode.RightArrow;
    private const KeyCode JumpKey = KeyCode.Space;
    private const KeyCode AttackKey = KeyCode.Mouse0;
    private const KeyCode AbilityKey = KeyCode.LeftShift;

    [SerializeField] private float _leftDirectionRotateAngle;
    [SerializeField] private float _rightDirectionRotateAngle;

    public event Action<float> LeftRunKeyPressed;
    public event Action<float> RightRunKeyPressed;
    public event Action AttackKeyPressed;
    public event Action JumpKeyPressed;
    public event Action AbilityKeyPressed;

    private void Update()
    {
        if (Input.GetKeyDown(AttackKey))
            AttackKeyPressed?.Invoke();

        if (Input.GetKeyDown(JumpKey))
            JumpKeyPressed?.Invoke();

        if (Input.GetKey(LeftKey))
            LeftRunKeyPressed?.Invoke(_leftDirectionRotateAngle);

        if (Input.GetKey(RightKey))
            RightRunKeyPressed?.Invoke(_rightDirectionRotateAngle);

        if (Input.GetKey(AbilityKey))
            AbilityKeyPressed?.Invoke();
    }
}