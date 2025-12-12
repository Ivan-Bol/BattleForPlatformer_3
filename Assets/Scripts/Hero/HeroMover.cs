using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class HeroMover : MonoBehaviour
{
    [SerializeField] private CollisionDetector _detector;
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private HeroAnimator _animator;
    [SerializeField] private Rotator _rotator;
    [SerializeField] private float _runSpeed;
    [SerializeField] private float _jumpHeight;

    private Rigidbody2D _rigidbody;

    private void OnEnable()
    {
        _inputReader.LeftRunKeyPressed += RunLeft;
        _inputReader.RightRunKeyPressed += RunRight;
        _inputReader.JumpKeyPressed += Jump;
    }

    private void OnDisable()
    {
        _inputReader.LeftRunKeyPressed -= RunLeft;
        _inputReader.RightRunKeyPressed -= RunRight;
        _inputReader.JumpKeyPressed -= Jump;
    }

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        _rigidbody.useAutoMass = true;
        _rigidbody.freezeRotation = true;
    }

    private void RunLeft(float rotateAngle)
    {
        _animator.LaunchRunAnimation();
        _rotator.Rotate(rotateAngle);
        transform.Translate(_runSpeed * Vector2.left * Time.deltaTime);
    }

    private void RunRight(float rotateAngle)
    {
        _animator.LaunchRunAnimation();
        _rotator.Rotate(rotateAngle);
        transform.Translate(_runSpeed * Vector2.right * Time.deltaTime);
    }

    private void Jump()
    {
        if (_detector.IsGround)
        {
            _animator.LaunchJumpAnimation();
            transform.position = new Vector2(transform.position.x, transform.position.y + _jumpHeight);
        }
    }
}