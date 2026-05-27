using UnityEngine;

public class playerenterarena : MonoBehaviour
{
    public GameObject player;
    public bool traptheplayer = false;
    public GameObject bars;
    public Animator boss;
    public GameObject scenecamera;
    public GameObject cCamera;
    public GameObject player_cinecamera;
    public blockspawner blockspawner;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Start()
    {
        scenecamera.SetActive(false);
        player = GameObject.FindGameObjectWithTag("Player");
        cCamera = GameObject.FindGameObjectWithTag("MainCamera");
        player_cinecamera = GameObject.Find("CinemachineCamera");
        // player_camera = transform.Find("
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            boss.SetBool("Isplayerentered", true);
            cCamera.SetActive(false);
            player_cinecamera.SetActive(false);
            scenecamera.SetActive(true);
            bars.SetActive(true);
            traptheplayer = true;
            blockspawner.StartCoroutine(blockspawner.Spawnblocks());
        }
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
