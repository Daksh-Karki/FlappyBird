using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spawnerscript : MonoBehaviour
{
    public GameObject pipe;
    public Queue<GameObject> pipes = new Queue<GameObject>();
    private float timer = 0;
    public float spawnRate = 4;
    
    void Start()
    {
        pipes = new Queue<GameObject>();
        SpawnPipe();
    }

    void Update()
    {
        if (timer < spawnRate)
        {
            timer = timer + Time.deltaTime;
        }
        else
        {
            SpawnPipe();
            timer = 0;
        }
    }

    void SpawnPipe()
    {
        float spawn_position = Random.Range(-6, 7);
        GameObject Pipe = Instantiate(pipe, new Vector3(transform.position.x, spawn_position, 0), Quaternion.identity);
        pipes.Enqueue(Pipe);
    }
}
