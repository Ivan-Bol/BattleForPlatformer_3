using System;
using System.Collections;
using UnityEngine;

public class HeroDetector : MonoBehaviour
{
    [SerializeField] private Attacker _attacker;
    [SerializeField] private float _foundRadius;
    [SerializeField] private float _attackDelay;

    private Coroutine _coroutine;

    public event Action<Hero> HeroFounded;
    public event Action HeroLosed;

    private void Update()
    {
        TryFoundHero();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent<IDamageable>(out IDamageable health))
            _coroutine = StartCoroutine(GiveDamage(health));
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent<IDamageable>(out _))
            Quiet();
    }

    private void TryFoundHero()
    {
        Collider2D[] collider = Physics2D.OverlapCircleAll(transform.position, _foundRadius);

        for (int i = 0; i < collider.Length; i++)
        {
            if (collider[i].gameObject.TryGetComponent<Hero>(out Hero hero))
            {
                HeroFounded?.Invoke(hero);

                break;
            }
            else
            {
                HeroLosed?.Invoke();
            }
        }
    }

    private void Quiet()
    {
        if (_coroutine != null)
        {
            StopCoroutine(_coroutine);
            _coroutine = null;
        }
    }

    private IEnumerator GiveDamage(IDamageable health)
    {
        var wait = new WaitForSeconds(_attackDelay);
        bool isWork = true;

        while (isWork)
        {
            _attacker.Attack(health);

            yield return wait;
        }
    }
}