using UnityEngine;

public class sliderbehaviour : MonoBehaviour
{
    public playerenterarena playerenterarena;
    public GameObject slider;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       slider.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (playerenterarena.traptheplayer == true)
        {
           slider.SetActive(true);
        }
        
    }
}
