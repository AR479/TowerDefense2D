using System.Collections.Generic;
using UnityEngine;


public class Tower : MonoBehaviour
{
    [SerializeField] private TowerData data;
    private CircleCollider2D _circleCollider;

    private List<Enemy> _enemiesInRange;
    private ObjectPool pool;
    private float _shootInterval;

    void Start()
    {
        _circleCollider = GetComponent<CircleCollider2D>();
        _circleCollider.radius = data.range;
        _enemiesInRange = new List<Enemy>();
        pool = GameObject.Find("BulletPool").GetComponent<ObjectPool>();

        _shootInterval = data.shootInterval;
    }

    // Update is called once per frame
    void Update()
    {
        _shootInterval -= Time.deltaTime;
        if (_shootInterval <= 0)
        {
            _shootInterval = data.shootInterval;
            shoot();
        }
           
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position, data.range);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Enemy enemy = collision.GetComponent<Enemy>();
            _enemiesInRange.Add(enemy);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Enemy enemy = collision.GetComponent<Enemy>();
            if (_enemiesInRange.Contains(enemy))
            {
                _enemiesInRange.Remove(enemy);
            }
        }
    }

    public void shoot()
    {
        _enemiesInRange.RemoveAll(enemy => enemy == null || !enemy.gameObject.activeInHierarchy);
        if (_enemiesInRange.Count > 0)
        {            
            GameObject bulletObj = pool.GetObject();
            bulletObj.transform.position = transform.position;
            bulletObj.SetActive(true);
            bulletObj.GetComponent<Bullet>().bulletShoot(_enemiesInRange[0].gameObject, data);           
        }
    }
}
