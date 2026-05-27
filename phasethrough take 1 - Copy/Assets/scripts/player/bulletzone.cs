using UnityEngine;

public class bulletzone : MonoBehaviour
{
    public Collider2D bulletarea;

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("IsABullet"))
        {
            Destroy(collision.gameObject);
        }
    }
}
