using System.Collections.Generic;
using UnityEngine;

public class Waypoint : MonoBehaviour
{
    public Waypoint previousWaypoint;
    public Waypoint nextWaypoint;

    [Range(0f, 5f)] public float width = 1.0f;
    [Range(0f, 5f)] public float pointRadius = 1.0f;

    public List<Waypoint> branch;

    [Range(0f, 1f)]
    public float branchesRatio = 0.5f;

    public Vector3 GetPosition()
    {
        Vector3 minBounds = transform.position + transform.right * width / 2;
        Vector3 maxBounds = transform.position - transform.right * width / 2;

        return Vector3.Lerp(minBounds, maxBounds, Random.Range(0f, 1f));
    }
}
    
    
