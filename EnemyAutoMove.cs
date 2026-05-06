using UnityEngine;

public class EnemyAutoMove : MonoBehaviour
{
    public float speed = 2f;
    private Rigidbody2D rb;
    private int direction = 1;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(direction * speed, rb.linearVelocity.y);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Nabrak: " + collision.gameObject.name);

        if (collision.gameObject.name == "WallLeft" || collision.gameObject.name == "WallRight")
        {
            direction *= -1;

            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * direction;
            transform.localScale = scale;
        }
    }
}