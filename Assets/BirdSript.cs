using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BirdSript : MonoBehaviour
{
    public Rigidbody2D birdy;
    public float flapstrength = 10;
    public logicscript logic;
    public bool isAlive = true;
    
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("logic").GetComponent<logicscript>();
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space) == true && isAlive)
        {
            birdy.velocity = Vector2.up * flapstrength;
        }
        
        if(transform.position.y > 11 || transform.position.y < -12)
        {
            logic.gameOver();
            isAlive = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        logic.gameOver();
        isAlive = false;
    }
}
