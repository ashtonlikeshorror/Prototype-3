using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour

{
    private AudioSource playerAudio;
    public AudioClip jumpSound;
    public AudioClip crashSound;
    public ParticleSystem explosionParticle;
    public ParticleSystem dirtParticle;
    private Animator playerAnim;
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
    playerAnim = GetComponent<Animator>();
    playerAudio = GetComponent<AudioSource>();
    //update scene gravity
    }

    // Update is called once per frame
    void Update()
    {
    if (Input.GetKeyDown(KeyCode.Space) && isOnGround && !gameOver) //check if player pressed space and isonground var = true
    {
        playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);//makes player jump using force
        isOnGround = false;
        playerAnim.SetTrigger("Jump_trig");
        dirtParticle.Stop();
        playerAudio.PlayOneShot(jumpSound, 1.0f);
    }
    }
     private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Ground"))
        {
        isOnGround = true;
        dirtParticle.Stop();
        }
        else if (collision.gameObject.CompareTag("Obstacle"))
        {
            explosionParticle.Play();
            gameOver = true;
            Debug.Log("Game Over!");
            playerAnim.SetBool("Death_b", true);
            playerAnim.SetInteger("DeathType_int", 1);
            playerAudio.PlayOneShot(crashSound, 1.0f);
        }
    }
}
