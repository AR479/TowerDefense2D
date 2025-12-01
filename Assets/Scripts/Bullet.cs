using UnityEngine;

public class Bullet : MonoBehaviour
{
    //bool canMove;
    Transform _targetPos;
    TowerData _data;
    float _duration;
    float _damage;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (_duration <= 0)
        {
            gameObject.SetActive(false);
        }

        else{
            _duration -= Time.deltaTime;
            transform.position = Vector2.MoveTowards(transform.position,
                _targetPos.position, _data.projectileSpeed * Time.deltaTime);
        }
    }

    public void bulletShoot(GameObject targetPos, TowerData data)
    {
        //transform is a reference type, so it will follow the player
        _targetPos = targetPos.transform;
        //canMove = true;
        _data = data;
        _duration = data.projectileDuration;
        _damage = data.damage;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            gameObject.SetActive(false);
            collision.gameObject.GetComponent<Enemy>().TakeDamage(_damage);
        }
    }
}
