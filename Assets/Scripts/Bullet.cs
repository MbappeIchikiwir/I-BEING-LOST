using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header ("Bullet Stats")]
    public float speed = 10f;
    public float lifeTime = 3f;

    public int damage = 1;
    private Rigidbody2D rb;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = transform.up * speed;
        Destroy(gameObject, lifeTime);
    }

    // Update is called once per frame
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Debug.Log("Bullet hit enemy");

            Destroy(gameObject);
        }
    }
}
