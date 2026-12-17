using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private AudioClip checkpointSound;
    private Transform currentCheckpoint;
    private Health playerHealth;
   private void Awake()
    {
       playerHealth = GetComponent<Health>(); 
    }

    // Update is called once per frame
    private void Respawn()
    {
        transform.position = currentCheckpoint.position; //Move player to checkpoint position 
        playerHealth.Respawn(); //Restore player health and reset animation
        //mOVE CAMER   TO Check room
        Camera.main.GetComponent<CameraController>().MoveToNewRoom(currentCheckpoint.parent);
    }
    //Activate checkPoints 
    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.transform.tag == "Checkpoint")
        {
            currentCheckpoint = collision.transform; //Store the checkpoint the we activated as the current ohe 
            SoundManager.instance.PlaySound(checkpointSound);
            collision.GetComponent<Collider2D>().enabled = false; //Deactivate Checkpoint coliider
            collision.GetComponent<Animator>().SetTrigger("apper"); //Trigger checkpoint animation
        }   
    }
}
