using UnityEngine;
using System.Collections.Generic;

public class EnemyMover : MonoBehaviour
{
    [SerializeField] private HeroDetector _detector;
    [SerializeField] private Rotator _rotator;
    [SerializeField] private List<Transform> _wayPoints;
    [SerializeField] private float _firstWayPointRotateAngle;
    [SerializeField] private float _lastWayPointRotateAngle;
    [SerializeField] private float _patrollingSpeed;
    [SerializeField] private float _pursueSpeed;

    private int _currentWayPoint = 0;

    private void OnEnable()
    {
        _detector.HeroFounded += Pursue;
        _detector.HeroLosed += Patrolling;
    }

    private void OnDisable()
    {
        _detector.HeroFounded -= Pursue;
        _detector.HeroLosed -= Patrolling;
    }

    private void Patrolling()
    {
        if (transform.position == _wayPoints[_currentWayPoint].position)
            _currentWayPoint = (_currentWayPoint + 1) % _wayPoints.Count;

        if (_currentWayPoint == 0)
        {
            _rotator.Rotate(_firstWayPointRotateAngle);
        }
        else
        {
            _rotator.Rotate(_lastWayPointRotateAngle);
        }

        transform.position = Vector2.MoveTowards(transform.position, _wayPoints[_currentWayPoint].position, _patrollingSpeed * Time.deltaTime);
    }

    private void Pursue(Hero hero)
    {
        _rotator.Rotate(hero.transform.rotation.y);
        Vector3 direction = new Vector3(hero.transform.position.x, transform.position.y);
        transform.position = Vector3.Lerp(transform.position, direction, _pursueSpeed * Time.deltaTime);
    }
}