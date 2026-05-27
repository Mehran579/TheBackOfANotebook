using UnityEngine;

public class blockbehaviour : MonoBehaviour
{
    public bool isonground;
    public Rigidbody2D blockrb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        blockrb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if(blockrb.linearVelocity.y == 0)
        {
         //   blockrb.linearVelocity = Vector2.zero;
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {

            isonground = true;
            blockrb.constraints = RigidbodyConstraints2D.FreezeAll;
            gameObject.layer = LayerMask.NameToLayer("Ground");
        }
        if (collision.gameObject.CompareTag("boss"))
        {
            Physics2D.IgnoreCollision(collision.gameObject.GetComponent<Collider2D>(),gameObject.GetComponent<Collider2D>());
        }
    }
}
