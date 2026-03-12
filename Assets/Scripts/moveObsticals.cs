using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class moveObsticals : MonoBehaviour
{
    public float Speed = 5;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = transform.position + (Vector3.left * Speed) * Time.deltaTime;

        if (transform.position.x < -50)
        {
            Destroy(gameObject);
        }
    }
}
