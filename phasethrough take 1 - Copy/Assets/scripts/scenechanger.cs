using UnityEngine;
using UnityEngine.SceneManagement;
public class scenechanger : MonoBehaviour
{
    public playercontroller playercontroller;


    void Update()
    {
        if (playercontroller.canwarp)
        {
            Debug.Log("cchanging sccenes");
            //SceneManager.LoadScene("level 1");
          //  SceneManager.LoadScene("Platforming section");
            //Spawnmanager
            playercontroller.canwarp = false;
      
        }
    }
    //void warping()
    //{
      //  if (playercontroller.canwarp)
        //{
      //      Debug.Log("changing scene");
        //}
    //}
}
