using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Waypoints : MonoBehaviour
{
    public static Waypoints Instance;
    public Transform[] waypoints;
    private Vector3 _targetPosition;

    private void Awake()
    {
        if (!Instance)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /*private void Start()
    {
        waypoints = GetComponentsInChildren<Transform>();
    }*/

    public Vector3 GetPosition(int index)
    {
        _targetPosition = waypoints[index].position;
        return _targetPosition;
    }

    private void OnDrawGizmos()
    {
        for(int i = 0; i < waypoints.Length - 1; i++)
        {
            Gizmos.DrawLine(waypoints[i].position, waypoints[i + 1].position);
        }
        
    }
}
