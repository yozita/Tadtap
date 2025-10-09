using System;
using UnityEngine;

public class FruitController : MonoBehaviour
{
    private string inPlayer = "y";

    void Start()
    {
        if (transform.position.y < 3.5)
        {
            inPlayer = "n";
        }
    }
    
    void Update()
    {
        if (inPlayer == "y")
        {
            GetComponent<Transform>().position = PlayerController.playerxPos;
        }
        
        if(Input.GetKeyDown("space"))
        {
           GetComponent<Rigidbody2D>().gravityScale = 1;
           inPlayer = "n";
           PlayerController.spawnedYet = "n";
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == gameObject.tag)
        {
            PlayerController.spawnPos = transform.position;
            PlayerController.newfruit = "y";
            PlayerController.whichFruit = int.Parse(gameObject.tag); //turn tag into int
            Destroy(gameObject);
        }
    }
}
