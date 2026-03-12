using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spawnPipes : MonoBehaviour
{
    public GameObject pipe;
    public float spawnRate;
    private float timer;
    public float distance = 10;

    // Start is called before the first frame update
    void Start()
    {
        create();
    }

    // Update is called once per frame
    void Update()
    {
        if (timer < spawnRate)
        {
            timer += Time.deltaTime;
        }
        else
        {
            create();
            timer = 0;
        }
    }

    void create()
    {
        float point = transform.position.y + Random.Range(-1 * distance, distance);
        Instantiate(pipe, new Vector3(transform.position.x, point, transform.position.z), transform.rotation);
    }
}
