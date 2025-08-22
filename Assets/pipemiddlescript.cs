using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pipemiddlescript : MonoBehaviour
{
    public logicscript logic;
    public BirdSript bird;

    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("logic").GetComponent<logicscript>();
        bird = GameObject.FindGameObjectWithTag("bird").GetComponent<BirdSript>();
    }

    void Update()
    {
        
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == 3 && bird.isAlive)
        {
            logic.addScore(1);
        }
    }
}
