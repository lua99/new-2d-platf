using UnityEngine;

public class PlayerBullet : MonoBehaviour
{
    public float bulletSpeed;
    private Rigidbody2D rb;

    public GameObject explosionEffect;

    private void Awake()
    {
        Destroy(gameObject, 2f);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (Player.instance.isFacingright)
        {
            rb.linearVelocity = transform.right * bulletSpeed;
        }

        else if (!Player.instance.isFacingright)
        {
            rb.linearVelocity = -transform.right * bulletSpeed;
        }


    }

    // Update is called once per frame
    void Update()
    {
        
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            Audiomanager.instance.PlaySfx(2);
            Instantiate(explosionEffect, transform.position, Quaternion.identity);
            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }
}
