using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class damagewhenhittingenemy : MonoBehaviour
{
    public Slider splayerhealth;
    public int playerhealth = 5;
    public Rigidbody2D playerrb;
    public float forceAmount;
    public Collider2D playerhitbox;
    public bool isknockedback;

    private void OnTriggerEnter2D(Collider2D other)
    {

        if (other.IsTouching(playerhitbox))
        {
            

            if (other.gameObject.CompareTag("enemy"))
            {
                if (other.isTrigger)  return;
                Debug.Log("Hit by: " + other.name + " | Collider: " + other.GetInstanceID());
                isknockedback = true;
                Invoke(nameof(resetknockback), 0.5f);
                playerrb.linearVelocity = Vector2.zero;

                Vector2 dir = (transform.position - other.transform.position).normalized;
                playerrb.linearVelocity = dir * forceAmount;

                //playerrb.AddForce(new Vector2(1, 1) * forceAmount, ForceMode2D.Impulse);
                //Debug.Log(playerrb.linearVelocity);
                playerhealth -= 1;


            }
            if (other.gameObject.CompareTag("boss"))
            {
                isknockedback = true;
                Invoke(nameof(resetknockback), 0.3f);
                playerrb.linearVelocity = Vector2.zero;
                Vector2 dir = (transform.position - other.transform.position).normalized;
                playerrb.linearVelocity = (dir * forceAmount) * forceAmount;
                playerhealth -= 1;
            }
            if (other.gameObject.CompareTag("bossblock"))
            {
                Rigidbody2D blockrb = other.gameObject.GetComponent<Rigidbody2D>();
                if(blockrb.linearVelocity != Vector2.zero)
                {
                    isknockedback = true;
                    Invoke(nameof(resetknockback), 0.5f);
                    playerhealth -= 1;
                }
            }

        }
    }
    private void Update()
    {
        if(playerhealth == 0)
        {
           Destroy(gameObject);
           
        }
        splayerhealth.value = playerhealth;
  

        
    }
    private void resetknockback()
    {
        isknockedback = false;
    }
}
