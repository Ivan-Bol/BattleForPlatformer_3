using UnityEngine;

public class EnemyDetector : MonoBehaviour
{
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private Attacker _attacker;
    [SerializeField] private float _foundRadius;
    [SerializeField] private string _maskName;

    private void OnEnable()
    {
        _inputReader.AttackKeyPressed += TryDetect;
    }

    private void OnDisable()
    {
        _inputReader.AttackKeyPressed -= TryDetect;
    }

    private void TryDetect()
    {
        Collider2D collider = Physics2D.OverlapCircle(transform.position, _foundRadius);

        if (collider.gameObject.layer == LayerMask.NameToLayer(_maskName) && collider.gameObject.TryGetComponent<Health>(out Health health))
            _attacker.Attack(health);
    }
}