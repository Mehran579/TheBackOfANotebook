using UnityEngine;

public class dashtutorialshow : MonoBehaviour
{
    public GameObject dashtext;
    public Collider2D dashpoint;
    public Collider2D player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dashtext.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision == player)
        {
            dashtext.SetActive(true);
        }

    }
    void OnTriggerExit2D(Collider2D other)
    {
        if (other == player)
        {
            dashtext.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {


    }
}