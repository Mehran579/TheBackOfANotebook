using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public playercontroller playercontroller;
    public static GameManager Instance;
    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        
    }
    void Update()
    {
        if (playercontroller.canwarp)
        {
            Debug.Log("changing sccenes");
            SceneManager.LoadScene("level 1");
            //SceneManager.LoadScene("Platforming section");
            //Spawnmanager
            playercontroller.canwarp = false;

        }
    }
}
