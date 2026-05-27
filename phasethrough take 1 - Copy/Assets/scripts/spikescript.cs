using UnityEngine;

public class spikescript : MonoBehaviour
{
    public GameObject player;
    public GameObject spawnafterspikehit;
    public damagewhenhittingenemy damagescript;
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            player.transform.position = spawnafterspikehit.transform.position;
            damagescript.playerhealth -= 1;
            if (damagescript.playerhealth == 0)
            {
                Destroy(player);
            }

        }
        
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        damagescript = player.GetComponent<damagewhenhittingenemy>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
