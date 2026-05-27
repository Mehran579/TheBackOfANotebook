using UnityEngine;

public class enemycontroller : MonoBehaviour
{
    public ParticleSystem attackhit;
    public int EnemyHealth = 7;
    public float EnemySpeed = 3;
    public float Enemywalkingdistance;
    public Rigidbody2D erb;
    float timer;
    public SpriteRenderer mysprite;
    public meleeattack meleeattack;
    bool hashit;
    float knockbackTimer = 0.2f;
    public Vector3 position;
    GameObject hehe;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("IsABullet") )
        {
            EnemyHealth -= 1;
        }
        if (EnemyHealth == 0)
        {
            Destroy(gameObject);
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if(collision.CompareTag("slashattack") && meleeattack.isattacking && !hashit)
        {
            ParticleSystem effect = Instantiate(attackhit,transform.position, Quaternion.identity);
            hehe = effect.gameObject;
            erb.linearVelocity = Vector2.zero;
            position = collision.gameObject.transform.position;
            Vector2 dir = (transform.position - position).normalized;
            erb.linearVelocity = dir * 10f;
            EnemyHealth -= 1;
            hashit= true;
            knockbackTimer = 0.2f;
            Debug.Log(erb.linearVelocity);
            hehe.transform.localScale = new Vector3(dir.x, 1, 1);
        }
    }
   
    private void FixedUpdate()
    {
        if (hashit)
        {
            knockbackTimer -= Time.fixedDeltaTime;
            if(knockbackTimer <= 0)
            {
                Debug.Log(erb.linearVelocity);
                hashit = false;
            }
            return;
            
                
        };
        
        timer += Time.deltaTime;

        if (timer < Enemywalkingdistance)
        {
            erb.linearVelocity = new Vector2(1 * EnemySpeed, erb.linearVelocity.y);
            mysprite.flipX = false;

        }
        else if (timer < 2 * Enemywalkingdistance)
        {
            erb.linearVelocity = new Vector2(-1 * EnemySpeed, erb.linearVelocity.y);
            mysprite.flipX = true;

        }
        else
        {
            timer = 0;
        }



        if (EnemyHealth <= 0)
        {
            Destroy(gameObject);
        }

    }
    private void Update()
    {
        if (EnemyHealth <= 0)
        { 
            Destroy (gameObject);
        }
        //Debug.Log(erb.linearVelocity);
    }
}
