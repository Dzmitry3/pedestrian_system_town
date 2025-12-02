using System;
using UnityEngine;
using UnityEngine.AI;


public class CharacterNavigationController : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private float _stopDistance;
    [SerializeField] private float _rotationSpeed;
    //[SerializeField] private Vector3 _destination;
    [SerializeField] private string _waypointName;
    internal bool _bIsReachedDestination = false;
    private NavMeshAgent _agent;
    private void Start()
    {
        //_destination = transform.position;
        _agent = GetComponent<NavMeshAgent>();
        _agent.speed = _speed;
        _agent.stoppingDistance = _stopDistance;
        _agent.angularSpeed = _rotationSpeed;
        _agent.updateRotation = true; 
        _bIsReachedDestination = true;
    }
    private void Update()
    {
        if (_agent.pathPending)
        {
            _bIsReachedDestination = false;
            return;
        }
        if (_agent.remainingDistance <= _agent.stoppingDistance)
        {
            _bIsReachedDestination = true;
        }
        else
        {
            _bIsReachedDestination = false;
        }
    }
    public void SetDestination(Vector3 pointPosition, string waypointName)
    {
        _waypointName = waypointName;
        _bIsReachedDestination = false;
        _agent.SetDestination(pointPosition);
    }
}