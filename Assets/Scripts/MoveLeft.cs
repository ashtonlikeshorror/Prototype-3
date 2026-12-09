using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveLeft : MonoBehaviour
{
    private float leftBound = -15;
    // Start is called before the first frame update
    void Start()
    {
    PlayerController = GameObject.Find("Player").GetComponent<PlayerController>();
    }

    public float speed = 30;
    private PlayerController PlayerController;
    void Update()
    {
        if(PlayerController.gameOver == false)
        {
        transform.Translate(Vector3.left * Time.deltaTime * speed);
        }
        if(transform.position.x < leftBound && gameObject.CompareTag("Obstacle"))
        {
            Destroy(gameObject);
        }
    }
}
