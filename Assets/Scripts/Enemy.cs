using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    private int _currentWaypoint = 0;
    private Vector3 _targetPosition;
    [SerializeField] float maxHealth;
    float health;

    // Start is called before the first frame update
    void OnEnable()
    {
        _currentWaypoint = 0;
        _targetPosition = Waypoints.Instance.GetPosition(_currentWaypoint);
        health = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, _targetPosition
            , moveSpeed * Time.deltaTime);


        float distance = (transform.position - _targetPosition).magnitude;
        if (distance < 0.1f)
        {           
            if (_currentWaypoint == Waypoints.Instance.waypoints.Length - 1)
            {
                gameObject.SetActive(false);
                return;
            }
            else
            {
                _currentWaypoint++;
                _targetPosition = Waypoints.Instance.GetPosition(_currentWaypoint);
            }
           
        }
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
        if (health <= 0)
        {
            gameObject.SetActive(false);
        }
    }
}
