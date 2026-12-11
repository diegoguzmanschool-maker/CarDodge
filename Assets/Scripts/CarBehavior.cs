using UnityEngine;
using DG.Tweening;

public class CarBehavior : MonoBehaviour
{
    private float speed = 15f;
    private float topLimit = -37.2f;
    private float bottomLimit = 8.2f;
    public GameManager gameManager;
    private Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        GetGameManager();
        rb = GetComponent<Rigidbody>();
        gameManager.livesEnable = false;
    }

    void GetGameManager()
    {
        GameObject gameManagerObj = GameObject.FindGameObjectWithTag("GameManager");
        gameManager = gameManagerObj.GetComponent<GameManager>();
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        MoveCarProvisionary();
        if (rb.IsSleeping())
        {
            rb.WakeUp();
        }
    }

    public void MoveCarProvisionary()
    {
        if (transform.position.x < topLimit)
        {
            gameObject.transform.position = new Vector3(topLimit, 0, gameObject.transform.position.z);
        }
        else if (transform.position.x > bottomLimit)
        {
            gameObject.transform.position = new Vector3(bottomLimit, 0, gameObject.transform.position.z);
        }
        else MoveCar();
    }

    private void MoveCar()
    {
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        float posZ = horizontalInput * speed * Time.deltaTime;
        float posX = -verticalInput * speed * Time.deltaTime;

        gameObject.transform.position += new Vector3(posX, 0, 0);

        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.D))
        {
            MoveCarHorizontally(horizontalInput);
        }
    }

    private void MoveCarHorizontally(float horizontalInput)
    {
        Vector3 newPos = new Vector3(gameObject.transform.position.x, 0, 3.5f * horizontalInput);
        transform.DOMove(newPos, 1f).SetEase(Ease.OutBack);
    }

    private void OnCollisionEnter(Collision collision)
    {
        GameOverConditional(collision);
    }

    protected virtual void GameOverConditional(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            Debug.Log("Game Lost");
            gameManager.GameOver();
        }
    }
}

/* 
To Add: 
 - Movement Platform
 - Car Movement
 - Obstcle Spawning
 - Lose Condition
 - Point Condition - when car is axis position more than obstacle position
 - Car Attributes
 - Main Menu implementation
 - Shop UI implementation
 - Shop Platform
 */