using UnityEngine;

[RequireComponent(typeof(Animator))]
public class HeroAnimator : MonoBehaviour
{
    [SerializeField] private Health _health;
    [SerializeField] private Attacker _attacker;

    private Animator _animator;

    private readonly int Running = Animator.StringToHash(nameof(Running));
    private readonly int Jumping = Animator.StringToHash(nameof(Jumping));
    private readonly int Attacking = Animator.StringToHash(nameof(Attacking));
    private readonly int Hiting = Animator.StringToHash(nameof(Hiting));
    private readonly int Die = Animator.StringToHash(nameof(Die));

    private void OnEnable()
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
        _animator.SetBool(Running, false);
        _animator.SetBool(Jumping, false);
        _animator.SetBool(Attacking, false);
        _animator.SetBool(Hiting, false);
        _animator.SetBool(Die, false);
    }

    public void LaunchRunAnimation()
    {
        _animator.SetBool(Running, true);
    }

    public void LaunchJumpAnimation()
    {
        _animator.SetBool(Jumping, true);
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