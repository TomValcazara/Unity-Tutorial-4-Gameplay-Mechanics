using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    private Rigidbody playerRb;
    private float speed = 10.0f;
    private GameObject focalPoint;
    public bool hasPowerup;
    private float powerupStrength = 15.0f;
    private int lifeCounter = 3;

    public GameObject powerupIndicator;

    //Transform MainCam = Camera.main.transform;
    public GameObject heartList;
    public GameObject gameOverMessage;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        focalPoint = GameObject.Find("Focal Point");
    }

    // Update is called once per frame
    void Update()
    {
        float forwardInput = Input.GetAxis("Vertical");
        //playerRb.AddForce(Vector3.forward * speed * forwardInput);        
        playerRb.AddForce(focalPoint.transform.forward * speed * forwardInput);
        powerupIndicator.transform.position = transform.position + new Vector3(0, -0.5f, 0);
        if (transform.position.y < -6) //Player fell from platform
        {
            //Debug.Log("Gotin");
            if (lifeCounter <= 0)
            {
                //Delete Player
                // Debug.Log("Game Over");
                // enabled = false;
                // Destroy(gameObject);
                //return;
                //Hides the player
                //gameObject.SetActive(false);
                gameOverMessage.SetActive(true);
                //Game Over
            }
            else
            {
                //Respaw Player
                lifeCounter -= 1;
                Debug.Log("Lost a Life");
                transform.position = Vector3.zero;
                playerRb.linearVelocity = Vector3.zero;
                playerRb.angularVelocity = Vector3.zero;
                //remove a heart
                var lastHeart = heartList.transform.GetChild(heartList.transform.childCount - 1);
                Destroy(lastHeart.gameObject);
                //if (MainCam.childCount > 0)
                // Get the last child
                // Transform lastChild = MainCam.GetChild(MainCam.childCount - 1);
                // // Destroy it
                // Destroy(lastChild.gameObject);

            }
                

        }
    }

    private void OnTriggerEnter(Collider other) 
    {
        if (other.CompareTag("Powerup"))
        {
            hasPowerup = true;
            Destroy(other.gameObject);
            StartCoroutine(PowerupCountdownRoutine());
            powerupIndicator.gameObject.SetActive(true); 
        }
    }
    IEnumerator PowerupCountdownRoutine()
    {
        yield return new WaitForSeconds(7);
        hasPowerup = false;
        powerupIndicator.gameObject.SetActive(false);
    }

    private void OnCollisionEnter(Collision collision) 
    {
        if (collision.gameObject.CompareTag("Enemy") && hasPowerup) 
        {
            Rigidbody enemyRigidbody = collision.gameObject.GetComponent<Rigidbody>();
            Vector3 awayFromPlayer = (collision.gameObject.transform.position - transform.position);
            Debug.Log("Player collided with " + collision.gameObject.name + " with powerup set to " + hasPowerup);
            enemyRigidbody.AddForce(awayFromPlayer * powerupStrength, ForceMode.Impulse);
        }
    }
}
