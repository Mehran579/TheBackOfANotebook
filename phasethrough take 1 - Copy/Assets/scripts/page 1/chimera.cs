using UnityEngine;

public class chimera : MonoBehaviour
{
    public playerenterarena playerenterarena;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (playerenterarena.traptheplayer == true)
        {
            gameObject.SetActive(true);
        }
        
    }
}
