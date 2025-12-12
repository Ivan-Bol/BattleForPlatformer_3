using UnityEngine;
using UnityEngine.UI;

public class ValueChanger : MonoBehaviour
{
    [SerializeField] protected Slider Slider;
    [SerializeField] protected Health Health;

    protected float CurrentValue;

    protected void OnEnable()
    {
        Health.ValueChanged += ChangeSliderValue;
    }

    protected void OnDisable()
    {
        Health.ValueChanged -= ChangeSliderValue;
    }

    protected virtual void Start()
    {
        ChangeSliderValue();
    }

    protected virtual void ChangeSliderValue()
    {
        CurrentValue = GetCurrentValue(Health.CurrentValue);
        Slider.value = CurrentValue;
    }

    protected float GetCurrentValue(float value)
    {
        return value / Health.MaxValue;
    }
}