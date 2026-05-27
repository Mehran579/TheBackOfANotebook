using UnityEngine;

public class jumptutorialshow : MonoBehaviour
{
    public GameObject jumptext;
    public Collider2D jumppoint;
    public Collider2D player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        jumptext.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision == player)
        {
            jumptext.SetActive(true);
        }
        
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if (other == player)
        {
            jumptext.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
        
    }
}
