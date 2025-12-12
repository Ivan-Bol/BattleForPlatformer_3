using TMPro;
using UnityEngine;

public class SuckerView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private HealthSucker _sucker;

    private void OnEnable()
    {
        _sucker.WorkValueChanged += PrintSuckTime;
        _sucker.ReloadValueChanged += PrintReloadTime;
        _sucker.AbilityReloaded += PrintReadiness;
    }

    private void OnDisable()
    {
        _sucker.WorkValueChanged -= PrintSuckTime;
        _sucker.ReloadValueChanged -= PrintReloadTime;
        _sucker.AbilityReloaded -= PrintReadiness;
    }

    private void Start()
    {
        PrintReadiness();
    }

    private void PrintReadiness()
    {
        _text.text = "Способность готова к использованию";
    }

    private void PrintSuckTime(int value)
    {
        _text.text = "Время работы способности: " + value.ToString();
    }

    private void PrintReloadTime(int value)
    {
        _text.text = "Время перезарядки способности: " + value.ToString();
    }
}