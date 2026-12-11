using UnityEngine;

public class PlatformBehavior : MonoBehaviour
{
    private float speed = 15f;
    public GameManager gameManager;

    public GameObject[] obstacles = new GameObject[3];
    private float roadLength = 25f;
    private float marginBetweenItems = 20f;
    private float fullMargin;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject gameManagerObj = GameObject.FindWithTag("GameManager"); 
        gameManager = gameManagerObj.GetComponent<GameManager>();
        if (gameManager == null)
        {
            Debug.Log("Game Manager Not Found"); 
        }
        if (gameManager.obstacleTimeOut == 0)
        {
            GenerateObstacles();
        }
        else
        {
            gameManager.obstacleTimeOut--;
        } 
    }

    // Update is called once per frame
    void Update()
    {
        PlatformRespawnConditional(); 
        MovePlatform(); 
    }

    private void MovePlatform()
    {
        gameObject.transform.position += Vector3.right * speed * Time.deltaTime; 
    }

    private void PlatformRespawnConditional()
    {
        if (gameObject.transform.position.x >= 56.8)
        {
            gameManager.SpawnPlatform();
            Destroy(gameObject);
        }
        // 12.24 to -40.736
    }

    public void GenerateObstacles()
    {
        for (float i = roadLength; i > -40.736; i -= fullMargin)
        {
            GameObject obstacle = obstacles[Random.Range(0, obstacles.Length)];
            Collider obstacleCollider = obstacle.GetComponent<Collider>();

            float obstaclePosZ = (Random.Range(0, 2) == 0) ? 3.5f : -3.5f;
            float obstacleLengthSize = obstacleCollider.bounds.size.x;
            float newFullMargin = obstacleLengthSize + marginBetweenItems;
            fullMargin = newFullMargin;
            GameObject newObstacle = Instantiate(obstacle, transform);
            newObstacle.transform.localPosition = new Vector3(i, 0, obstaclePosZ);
            newObstacle.transform.localRotation = Quaternion.identity;


        }
    }


}
