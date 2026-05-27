using System.Collections;
using Unity.Mathematics;
using UnityEngine;


public class blockspawner : MonoBehaviour
{
    public GameObject[] presentblocks;
    public GameObject[] blocks;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //blocks = GameObject.FindGameObjectsWithTag("bossblock");
        Debug.Log(blocks.Length);
    }

    // Update is called once per frame
    void Update()
    {
        presentblocks = GameObject.FindGameObjectsWithTag("bossblock");
    }
    public IEnumerator Spawnblocks()
    {
        float randomtime = UnityEngine.Random.Range(6, 12);
        yield return new WaitForSeconds(randomtime);
        Spawnblock();

    }
    void Spawnblock()
    {
        float _spawnatx = UnityEngine.Random.Range(93, 120);
        Vector2 _spawnpoint = new Vector2(_spawnatx, 9);
        if(presentblocks.Length < 13)
        {
            GameObject spawnedblock = Instantiate(blocks[UnityEngine.Random.Range(0, blocks.Length )],_spawnpoint,quaternion.identity);
            Destroy(spawnedblock, UnityEngine.Random.Range(7,13));
        }
    }
}
