using UnityEngine;

public class Enemy : MonoBehaviour
{
    float health = 50.0f;
    float moveSpeed = 3f;

    public GameObject explosionPrefab;

    private void TakeDamege(int value)
    {
        health -= value;
        if(health <= 0)
        {
            Die();
        }
    }



    //public void TakeDamage(float ratio)
    //{
    //    health -= (int)(health * ratio);
    //}


    void Die()
    {
        //EventManager.RunEnemyDieEvent();
        Destroy(this.gameObject);
        Instantiate(explosionPrefab, transform.position, Quaternion.identity);

    }

    public float GetHealth()
    {
        return health;
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            TakeDamege(10);
            collision.gameObject.SetActive(false);
        Debug.Log("Health : " + health);
        }
        if (collision.gameObject.CompareTag("Player"))
        {
            Die();  
            Debug.Log("Die");
        }
    }

    public virtual void Move() { }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.down * moveSpeed * Time.deltaTime);
    }
}
