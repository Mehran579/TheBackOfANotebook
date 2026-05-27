using System;
using System.Dynamic;
using UnityEngine;
//using UnityEngine.UIElements;
using UnityEngine.UI;

public class bosscontroller : MonoBehaviour
{
    public float raycastradius;
    public float castdistance;
    public LayerMask groundlayer;
    public GameObject crashblock;
    public Transform crashshootposition;
    public Slider healthbar;
    GameObject player;
    Collider2D[] playercols;
    public playerenterarena playerenterarena;
    public int BossHealth = 50;
    public Animator bossanimator;
    public Rigidbody2D bossrb;
    public Vector3 position;
    bool hashit;
    float knockbackTimer = 0.2f;
    float timer;
    meleeattack meleeattack;
  //  bool collisionenabled = false;
    // public playerenterarena playerenterarena;
    float x;
    float vx;
    float vy;
    public Vector2 finalvelocity;
    // public bool jumpingnow = false;
    public GameObject[] fallingblocks;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (GameObject p in fallingblocks)
        {
            Physics2D.IgnoreCollision(p.GetComponent<Collider2D>(),gameObject.GetComponent<Collider2D>());
          
        }
        bossrb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player");
        meleeattack = player.GetComponent<meleeattack>();
        playercols = player.GetComponents<Collider2D>();
        foreach (Collider2D p in playercols)
        {
            Physics2D.IgnoreCollision(p, gameObject.GetComponent<Collider2D>());


        }

        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("IsABullet"))
        {
            if (playerenterarena.traptheplayer)
            {
                BossHealth -= 1;
            }
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("slashattack") && !hashit && meleeattack.isattacking)
        {
            bossrb.linearVelocity = Vector2.zero;
            position = collision.gameObject.transform.position;
            Vector2 dir = (transform.position - position).normalized;
            
            bossrb.linearVelocity = dir * 3f;
            hashit = true;
            knockbackTimer = 0.2f;
            if (playerenterarena.traptheplayer)
            {
                BossHealth -= 1;
            }
            Debug.Log("boss'veloctiy while getting hit " + bossrb.linearVelocity.ToString());
        }
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        if (hashit)
        {
            knockbackTimer -= Time.fixedDeltaTime;
            if (knockbackTimer <= 0)
            {
                
                Debug.Log("boss's velocity is"+ bossrb.linearVelocity.ToString());
                hashit = false;
            }
            return;


        }
        ;

        timer += Time.deltaTime;
    }
        void Update()
    {
        if (playerenterarena.traptheplayer)
        {
            foreach (Collider2D p in playercols)
            {
                Physics2D.IgnoreCollision(p,gameObject.GetComponent<Collider2D>(),false);
            }
        }
      //  collisionenabled = true;


        if(BossHealth == 25)
        {
            bossanimator.SetBool("IsJumping", true);
        }
        if(BossHealth <= 0)
        {
            Destroy(gameObject);
        }


        healthbar.value = BossHealth;
        //if()
    }
    public void dojumping()
    {
        // player = GameObject.FindGameObjectWithTag("Player");
        float g = MathF.Abs(Physics2D.gravity.y * bossrb.gravityScale);
        x = player.transform.position.x - bossrb.gameObject.transform.position.x;
        vy = Mathf.Sqrt(2 * g * 10f);
        float tup = vy / g;
        float Ttotal = tup * 2;
        vx = x / Ttotal;
        finalvelocity = new Vector2(vx, vy);
        bossrb.linearVelocity = new Vector2(vx, vy);
        
    }
    public void isjumping()
    {
      //  issjumping = true;
    }
    public void stopthejumpslide()
    {
        bossrb.linearVelocity = Vector2.zero;
    }
    public void jump()
    {
        Invoke("issjumping", 0.5f);
        Invoke("dojumping", 0.5f);
        Invoke("stopthejumpslide", 1.7f);
    }
    public bool isGrounded()
    {
        if (Physics2D.CircleCast(transform.position, raycastradius, -transform.up, castdistance, groundlayer))
        {

           // jumpingnow = false;
            return true;
        }
        else
        {
            return false;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position - transform.up * castdistance, raycastradius);
    }
}
