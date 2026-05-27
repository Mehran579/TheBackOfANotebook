using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
public class projectileattackscript : MonoBehaviour
{
    public float bulletspeed = 4f;
    public float bulletcooldown;
    float bulletspawned;
    public GameObject projectileprefab;
    public playercontroller Playerc;
    public Transform shootposition;
    public float bulletdisappeartime;
    //public Collider2D bulletspaceright;
    //public Collider2D bulletspaceleft;
    //public float directionOfBullet;
  
    public void PAttack(InputAction.CallbackContext context)
    {
        if (Time.time >= bulletspawned)
        {
            shoot();
            bulletspawned = Time.time + bulletcooldown;
        }
    }
    private void shoot()
    {
        Playerc = GetComponent<playercontroller>();
        GameObject bullet = Instantiate(projectileprefab, shootposition.position, Quaternion.identity);
        Rigidbody2D bulletrb = bullet.GetComponent<Rigidbody2D>();
        if (Playerc.direction_scale == 1 || Playerc.direction_scale == 0)
        {
            bulletrb.linearVelocity = shootposition.right * bulletspeed;
            bullet.transform.localScale = new Vector3(0.23f, bullet.transform.localScale.y, bullet.transform.localScale.z);
        }
        else if (Playerc.direction_scale == -1)
        {
            bulletrb.linearVelocity = shootposition.right * -bulletspeed;
            bullet.transform.localScale = new Vector3(-0.23f, bullet.transform.localScale.y, bullet.transform.localScale.z);
        }
        
        Destroy(bullet, bulletdisappeartime);
    }
    //private void OnTriggerEnter2D(Collider2D collision)
    //{
    //    if (collision.gameObject.CompareTag("IsABullet"))
    //    {
    //        Destroy(collision.gameObject);
    //    }

    //}
}
