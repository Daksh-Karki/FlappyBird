using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pipemovescript : MonoBehaviour
{
    public float speed = 5;
    public float deadZone = -25;
    public spawnerscript spawn;
    
    void Start()
    {
        spawn = GameObject.FindGameObjectWithTag("spawn").GetComponent<spawnerscript>();
    }

    void Update()
    {
        transform.position = transform.position + (Vector3.left * speed) * Time.deltaTime;

        if (spawn.pipes.Peek().transform.position.x < deadZone)
        {
            Destroy(spawn.pipes.Dequeue());
        }
    }
}
