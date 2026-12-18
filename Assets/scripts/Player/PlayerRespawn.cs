
using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    private UIManager uiManager;
    private bool gameOverTriggered = false;

    private void Awake()
    {
        uiManager = FindObjectOfType<UIManager>();
    }

    // Called by Die animation event
    public void RespawnCheck()
    {
        if (gameOverTriggered) return;

        gameOverTriggered = true;

        Debug.Log("Die Animation Finished - Showing Game Over");

        uiManager.GameOver();
    }
}


//using UnityEngine;

//public class PlayerRespawn : MonoBehaviour
//{
//    [SerializeField] private AudioClip checkpoint;
//    private Transform currentCheckpoint;
//    private Health playerHealth;
//    private UIManager uiManager;

//    private void Awake()
//    {
//        playerHealth = GetComponent<Health>();
//        uiManager = FindObjectOfType<UIManager>();
//    }

//    public void RespawnCheck()
//    {
//        if (currentCheckpoint == null)
//        {
//            uiManager.GameOver();
//            return;
//        }

//        playerHealth.Respawn(); //Restore player health and reset animation
//        transform.position = currentCheckpoint.position; //Move player to checkpoint location

//        //Move the camera to the checkpoint's room
//        Camera.main.GetComponent<CameraController>().MoveToNewRoom(currentCheckpoint.parent);
//    }
//    private void OnTriggerEnter2D(Collider2D collision)
//    {
//        if (collision.gameObject.tag == "Checkpoint")
//        {
//            currentCheckpoint = collision.transform;
//            SoundManager.instance.PlaySound(checkpoint);
//            collision.GetComponent<Collider2D>().enabled = false;
//            collision.GetComponent<Animator>().SetTrigger("activate");
//        }
//    }
//}