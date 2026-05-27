using UnityEngine;

public class bossattack : MonoBehaviour
{
    GameObject player;
    damagewhenhittingenemy healthh;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            //healthh.playerhealth -= 1;
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        healthh = player.GetComponent<damagewhenhittingenemy>();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
