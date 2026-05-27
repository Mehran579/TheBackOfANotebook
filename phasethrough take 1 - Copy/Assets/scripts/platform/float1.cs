using UnityEngine;

public class float1 : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float speed;
    private Vector3 nextposition;
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        nextposition = pointB.position;
        
        // transform.position = Vector2.MoveTowards(transform.position, new Vector2(transform.position.x, 19f), 3f * Time.deltaTime);
      //  rb.linearVelocity = new Vector2(0f, 10f);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        transform.position = Vector3.MoveTowards(transform.position, nextposition, speed * Time.deltaTime);
        if(transform.position == nextposition)
        {
            nextposition = (nextposition == pointA.position) ? pointB.position : pointA.position;
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.transform.parent = transform;
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.transform.parent = null;
        }
    }
}
