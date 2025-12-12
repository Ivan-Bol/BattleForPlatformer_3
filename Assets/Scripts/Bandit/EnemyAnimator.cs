using UnityEngine;

[RequireComponent(typeof(Animator))]
public class EnemyAnimator : MonoBehaviour
{
    [SerializeField] private Health _health;
    [SerializeField] private Attacker _attacker;
    
    private Animator _animator;

    private readonly int Attacking = Animator.StringToHash(nameof(Attacking));
    private readonly int Hiting = Animator.StringToHash(nameof(Hiting));
    private readonly int Die = Animator.StringToHash(nameof(Die));

    public void OnEnable()
    {
        _health.PersonHited += LaunchHitAnimation;
        _health.PersonDied += LaunchDieAnimation;
        _attacker.PersonAttacked += LaunchAttackAnimation;
    }

    private void OnDisable()
    {
        _health.PersonHited -= LaunchHitAnimation;
        _health.PersonDied -= LaunchDieAnimation;
        _attacker.PersonAttacked -= LaunchAttackAnimation;
    }

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    private void FixedUpdate()
    {
        _animator.SetBool(Attacking, false);
        _animator.SetBool(Hiting, false);
        _animator.SetBool(Die, false);
    }

    private void LaunchAttackAnimation()
    {
        _animator.SetBool(Attacking, true);
    }

    private void LaunchHitAnimation()
    {
        _animator.SetBool(Hiting, true);
    }

    private void LaunchDieAnimation()
    {
        _animator.SetBool(Die, true);
    }
}