using UnityEngine;

public class HeroWallet : MonoBehaviour
{
    [SerializeField] private CollisionDetector _detector;

    private int _money;

    private void OnEnable()
    {
        _detector.MoneyIncreased += IncreaseMoney;
    }

    private void OnDisable()
    {
        _detector.MoneyIncreased -= IncreaseMoney;
    }

    private void IncreaseMoney()
    {
        _money++;
    }
}