using UnityEngine;

public class attacktutorialshow : MonoBehaviour
{
    public GameObject attacktext;
    public Collider2D attackpoint;
    public Collider2D player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        attacktext.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision == player)
        {
            attacktext.SetActive(true);
        }

    }
    void OnTriggerExit2D(Collider2D other)
    {
        if (other == player)
        {
            attacktext.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {


    }
}
