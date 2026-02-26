using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Target : MonoBehaviour
{
    [SerializeField] private List<Transform> _waypoints;
    [SerializeField] private float _speed;
    
    private int _waypointIndex = 0;

    private void Update()
    {
        if (transform.position == _waypoints[_waypointIndex].position)
        {
            _waypointIndex = (_waypointIndex + 1) % _waypoints.Count;
        }
        
        transform.position = Vector3.MoveTowards(transform.position, _waypoints[_waypointIndex].position, _speed * Time.deltaTime);
    }
}
