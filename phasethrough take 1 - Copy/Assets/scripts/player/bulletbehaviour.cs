using UnityEngine;

public class bulletbehaviour : MonoBehaviour
{

    public ParticleSystem bullethit;
    //public GameObject bullet;
    public float mewo;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Ground") || other.gameObject.layer == LayerMask.NameToLayer("obj"))
        {
            Destroy(gameObject);
        }
        else if (other.gameObject.CompareTag("enemy"))
        {
            Instantiate(bullethit, transform.position, Quaternion.identity);
            Destroy(gameObject, 0.05f);
        }
        else if (other.gameObject.CompareTag("boss"))
        {
            Instantiate(bullethit, transform.position, Quaternion.identity);
            Destroy(gameObject, 0.04f);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
