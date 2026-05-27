using JetBrains.Annotations;
using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
public class playercontroller : MonoBehaviour
{
  //  public Slider playerhealth;
    //public Camera maincamera;
    public SpriteRenderer sr;
    public Rigidbody2D playerrb;
    public LayerMask groundlayer;
    public Transform shootposition;
    Coroutine dashroutine;
    public damagewhenhittingenemy damagescript;
    public bool canwarp;
    public doorwork doorwork;
    [Header("Movement Stats")]
    public float movingspeed;
    public float jump;
    private Vector2 movement;
    //public Transform lookingdirection;
    [Header("Knockback")]
    private float speedinx;
    public float raycastradius;
    public float castdistance;
    public float direction_scale = 1;
    [Header("Dash Stats")]
    public float dashspeed;
    public float dashcooldown = 0.1f;
    public float dashduration;
    public bool isdashing;
    public bool candash = true;
    //Vector3 idlepos;
    public void Start()
    {
        direction_scale = 1;
        //idlepos = lookingdirection.localPosition;
    }
    private void FixedUpdate()
    {
        if (damagescript.isknockedback) { return; }
        if (isdashing) return;
        
        if (movement.x != 0)
        {
            speedinx = movement.x * movingspeed;

            playerrb.linearVelocity = new Vector2(speedinx, playerrb.linearVelocity.y);
        }
        if (movement.x == 0 && isGrounded())
        {
            playerrb.linearVelocity = new Vector2(0, playerrb.linearVelocity.y);
        }
        //if (movement.y == 1 && isGrounded() && playerrb.linearVelocity.x == 0)
        //{
        //    lookingdirection.localPosition = new Vector3(0, playerrb.position.y + 7, 0);
        //}
        //if (movement.y == -1 && isGrounded() && playerrb.linearVelocity.x == 0)
        //{
        //    lookingdirection.localPosition = new Vector3(0, playerrb.position.y - 6, 0);
        //}
        //if (movement.y == 0)
        //{
        //    lookingdirection.localPosition = new Vector3(lookingdirection.localPosition.x, lookingdirection.localPosition.y, 0);
        //}
        //if (isdashing == true)
        //{
        //    playerrb.linearVelocity = new Vector2(dashspeed , playerrb.linearVelocity.y);
        //}

    }

    public void Move(InputAction.CallbackContext context)
    {
        movement = context.ReadValue<Vector2>();
    }
    public void Jump(InputAction.CallbackContext context)
    {
        
        if (context.performed && isGrounded())
        {
            playerrb.linearVelocity = new Vector2(playerrb.linearVelocity.x , jump);
            //playerrb.AddForce(Vector2.up * jump, ForceMode2D.Impulse);

        }
        else if (context.canceled )
        {
            playerrb.linearVelocity = new Vector2(playerrb.linearVelocity.x, playerrb.linearVelocity.y * 0.5f);
            //playerrb.AddForce(Vector2.up * jump * 0.5f, ForceMode2D.Impulse);
        }
    }
    public void warp(InputAction.CallbackContext context)
    {
       // Debug.Log("EEE is pressed");
        if (context.performed && doorwork.insidethedoor)
        {
            Debug.Log("canwrap is true");
            canwarp = true;
        }
    }

    public bool isGrounded()
    {
        if (Physics2D.CircleCast(transform.position, raycastradius, -transform.up, castdistance, groundlayer))
        {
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
    void Update()
    {
        
        
        if (damagescript.isknockedback == true)
        {
            StartCoroutine(hehe());
            canceldash();
            Debug.Log("dash should be cancelled if dashing");
            playerrb.gravityScale = 3f;
        }
        
        if (isdashing) return;
        if (movement.x > 0)
        {
            sr.flipX = false;
            shootposition.localScale = new Vector3(1, 1, 1);
            shootposition.localPosition = new Vector3(2.76f, 0, 0);
            direction_scale = 1;
        }
        else if (movement.x < 0)
        {
            sr.flipX = true;
            shootposition.localScale = new Vector3(-1, 1, 1);
            shootposition.localPosition = new Vector3(-2.76f, 0, 0);
            direction_scale = -1;

        }
    }
    public void Dash(InputAction.CallbackContext context)
    {
        if (context.performed && candash && !damagescript.isknockedback)
        {
           dashroutine = StartCoroutine(dashcoroutine());
        }
    }
    public IEnumerator dashcoroutine()
    {
        candash = false;
        isdashing = true;
        float dashdirection = direction_scale;
        playerrb.linearVelocity = new Vector2(dashdirection * dashspeed, 0);
        float originalgravity = playerrb.gravityScale;
        playerrb.gravityScale = 0;
        yield return new WaitForSeconds(dashduration);
        playerrb.linearVelocity = new Vector2(0f, playerrb.linearVelocity.y);
        isdashing = false;
        playerrb.gravityScale = originalgravity;
        yield return new WaitForSeconds(dashcooldown);
        candash  = true;
    }
    public void canceldash()
    {
        if (dashroutine != null)
        {
            Debug.Log("dashshouldbecancelling");
            StopCoroutine(dashroutine);
        }
        isdashing = false;
        candash = true;
        //playerrb.gravityScale = normalgravity;

    }
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        //DontDestroyOnLoad(Camera.main);
    }

    public IEnumerator hehe()
    {
        Physics2D.IgnoreLayerCollision(LayerMask.NameToLayer("Player"), LayerMask.NameToLayer("enemy"), true);
        yield return new WaitForSeconds(1);
        Physics2D.IgnoreLayerCollision(LayerMask.NameToLayer("Player"), LayerMask.NameToLayer("enemy"), false);
    }
    public void vulnerable()
    {

    }
   

    
}
