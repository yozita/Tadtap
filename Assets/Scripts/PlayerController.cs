using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public Transform[] fruitObj; //fruits that can be dropped
    static public string spawnedYet = "n"; //knows which fruit has spawned last
    static public Vector2 playerxPos; //spawn fruits position moves with player
    static public Vector2 spawnPos; //position of new fruit spawns
    static public string newfruit = "n";
    static public int whichFruit = 0;
    
    private void Update()
    {
        spawnFruit();
        replaceFruit();
        
        if (Input.GetKey("a"))
        {
            GetComponent<Rigidbody2D>().linearVelocity = new Vector2(-2, 0);
        }
        
        if (Input.GetKey("d"))
        {
            GetComponent<Rigidbody2D>().linearVelocity = new Vector2(2, 0);
        }
        
        if ((!Input.GetKey("a")) && (!Input.GetKey("d")))
        {
            GetComponent<Rigidbody2D>().linearVelocity = new Vector2(0, 0);
        }

        playerxPos = transform.position;
    }

    void spawnFruit()
    {
        if (spawnedYet == "n")
        {
            StartCoroutine(spawntimer());
            spawnedYet = "y";
        }
    }

    void replaceFruit()
    {
        if (newfruit == "y")
        {
            newfruit = "n";
            Instantiate(fruitObj[whichFruit+1], spawnPos, fruitObj[0].rotation);
        }
    }
    
    IEnumerator spawntimer()
    {
        yield return new WaitForSeconds(0.75f);
        Instantiate(fruitObj[Random.Range(0, 4)], transform.position, fruitObj[0].rotation);
    }
}
