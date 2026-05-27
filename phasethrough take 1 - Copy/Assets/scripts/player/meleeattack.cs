using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class meleeattack : MonoBehaviour
{
    public float timebtwattack = 1;
    float starttimebtwattack;
    public Animator attackanimator;
    public bool attacktrigger = true;
    public bool isattacking = false;
    

    public void Attack(InputAction.CallbackContext context)
    {
        if (context.started && Time.time >= starttimebtwattack)
        {
            Attack();
            starttimebtwattack = Time.time + timebtwattack;
        }        
    }
    void Attack()
    {
        StartCoroutine(attackcoroutine());
        attacktrigger = true;
        attackanimator.SetTrigger("Attack");

    }

    IEnumerator attackcoroutine()
    {
        isattacking = true;
        //yield return new WaitForSeconds(0.1f);
        yield return new WaitForFixedUpdate();
        isattacking = false;
    }


    private void Update()
    {
        if (attacktrigger)
        {
            attacktrigger = false;
        }
    }
}
