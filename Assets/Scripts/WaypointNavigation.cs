using UnityEngine;
using Random =  UnityEngine.Random;

public class WaypointNavigation : MonoBehaviour
{
    [SerializeField] private Waypoint currentWaypoint;
   
    private int _direction;
    private CharacterNavigationController _characterNavigationController;

    private void Awake()
    {
        _characterNavigationController = GetComponent<CharacterNavigationController>();
    }

    private void Start()
    {
        _direction = Mathf.RoundToInt(Random.Range(0f, 1f));
        _characterNavigationController.SetDestination(currentWaypoint.GetPosition(), currentWaypoint.name);
    }

    private void Update()
    {
        if (_characterNavigationController._bIsReachedDestination)
        {
            if (_direction == 0)
            {
                if (currentWaypoint.nextWaypoint)
                {
                    currentWaypoint = currentWaypoint.nextWaypoint;
                }
                else
                {
                    currentWaypoint = currentWaypoint.previousWaypoint;
                    _direction = 1;
                }
            }
            else if (_direction == 1)
            {
                if (currentWaypoint.previousWaypoint)
                {
                    currentWaypoint = currentWaypoint.previousWaypoint;
                }
                else
                {
                    currentWaypoint = currentWaypoint.nextWaypoint;
                    _direction = 0;
                }
            }
            
            _characterNavigationController.SetDestination(currentWaypoint.GetPosition(), currentWaypoint.name);
        }
    }
}