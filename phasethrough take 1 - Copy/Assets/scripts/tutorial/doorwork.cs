using UnityEngine;
using UnityEngine.SceneManagement;

public class doorwork : MonoBehaviour
{
    public bool insidethedoor;
    public playercontroller playercontroller;

    public void Start()
    {
        playercontroller = GetComponent<playercontroller>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            insidethedoor = true;            
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            insidethedoor = false;
        }

    }
}
