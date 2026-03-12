using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BirdScript : MonoBehaviour
{
    public Rigidbody2D bird;
    public float flap;
    public Logic logic;
    public bool alive = true;

    // Start is called before the first frame update
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<Logic>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && alive)
        {
            bird.velocity = Vector2.up * flap;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        logic.endGame();
        alive = false;
    }
}
