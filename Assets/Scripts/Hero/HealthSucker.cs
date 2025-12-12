using System;
using System.Collections;
using UnityEngine;

public class HealthSucker : MonoBehaviour
{
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private Health _health;
    [SerializeField] private GameObject _sprite;
    [SerializeField] private int _pauseTime;
    [SerializeField] private int _suctionTime;
    [SerializeField] private float _suctionRadius;
    [SerializeField] private float _suckCount;
    [SerializeField] private string _maskName;

    private bool _isAbilityWork;

    public event Action<int> WorkValueChanged;
    public event Action<int> ReloadValueChanged;
    public event Action AbilityReloaded;

    private void OnEnable()
    {
        _inputReader.AbilityKeyPressed += ActivateAbility;
    }

    private void OnDisable()
    {
        _inputReader.AbilityKeyPressed -= ActivateAbility;
    }

    private void Start()
    {
        _isAbilityWork = false;
        _sprite.transform.localScale = new Vector3(_suctionRadius, _suctionRadius, 0);
        _sprite.SetActive(false);
    }

    private void ActivateAbility()
    {
        if (_isAbilityWork == false)
        {
            _sprite.SetActive(true);
            StartCoroutine(Suck());
        }
    }

    private void TryDetect()
    {
        Collider2D[] collider = Physics2D.OverlapCircleAll(transform.position, _suctionRadius);

        for (int i = 0; i < collider.Length; i++)
        {
            if (collider[i].gameObject.layer == LayerMask.NameToLayer(_maskName) && collider[i].gameObject.TryGetComponent<Health>(out Health enemyHealth))
            {
                enemyHealth.TakeDamage(_suckCount);
                _health.Heal(_suckCount);

                break;
            }
        }
    }

    private IEnumerator Suck()
    {
        var wait = new WaitForSeconds(1);
        _isAbilityWork = true;


        for (int i = _suctionTime; i > 0; i--)
        {
            WorkValueChanged?.Invoke(i);

            TryDetect();

            yield return wait;
        }

        StartCoroutine(ReloadAbility());

        yield break;
    }

    private IEnumerator ReloadAbility()
    {
        _sprite.SetActive(false);
        var wait = new WaitForSeconds(1);
        
        for (int i = _pauseTime; i > 0; i--)
        {
            ReloadValueChanged?.Invoke(i);

            yield return wait;
        }

        AbilityReloaded?.Invoke();
        _isAbilityWork = false;
        
        yield break;
    }
}