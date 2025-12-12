using System.Collections;
using UnityEngine;

public class Destroyer : MonoBehaviour
{
    [SerializeField] private Health _health;
    [SerializeField] private float _destroyDelay;

    private void OnEnable()
    {
        _health.PersonDied += Die;
    }

    private void OnDisable()
    {
        _health.PersonDied -= Die;
    }

    private void Die()
    {
        StartCoroutine(DestroyPerson());
    }

    private IEnumerator DestroyPerson()
    {
        var wait = new WaitForSeconds(_destroyDelay);

        yield return wait;

        Destroy(gameObject);
    }
}