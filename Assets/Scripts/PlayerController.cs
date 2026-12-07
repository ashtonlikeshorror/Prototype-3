using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody playerRb; // declares rigidbody var
    public float jumpForce;
    public float gravityModifier;//declare a public variable to control the gravity in the scene
    public bool isOnGround = true;
    public bool gameOver = false;
    // Start is called before the first frame update
    void Start()
    {
    playerRb = GetComponent<Rigidbody>(); //inititalizes the rigid body var
    Physics.gravity *= gravityModifier; 
    //update scene gravity
    }

    // Update is called once per frame
    void Update()
    {
    if (Input.GetKeyDown(KeyCode.Space) && isOnGround) //check if player pressed space and isonground var = true
    {
        playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);//makes player jump using force
        isOnGround = false;
    }
    }
     private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Ground"))
        {
        isOnGround = true;
        }
        else if (collision.gameObject.CompareTag("Obstacle"))
        {
            gameOver = true;
            Debug.Log("Game Over!");
        }
    }
}
