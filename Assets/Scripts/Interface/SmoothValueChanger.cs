using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class SmoothValueChanger : ValueChanger
{
    [SerializeField] private float _speed;
    
    private Coroutine _coroutine;

    protected override void Start()
    {
        CurrentValue = GetCurrentValue(Health.CurrentValue);
        Slider.value = CurrentValue;
    }

    protected override void ChangeSliderValue()
    {
        TryHaltChanging();

        _coroutine = StartCoroutine(ChangeValue());
    }

    private void TryHaltChanging()
    {
        if (_coroutine != null)
        {
            StopCoroutine(_coroutine);
            _coroutine = null;
        }
    }

    private IEnumerator ChangeValue()
    {
        CurrentValue = GetCurrentValue(Health.CurrentValue);

        while (Slider.value != CurrentValue)
        {
            Slider.value = Mathf.MoveTowards(Slider.value, CurrentValue, _speed * Time.deltaTime);

            yield return null;
        }
    }
}