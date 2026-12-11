using UnityEngine;

public class ProjectileBehavior : MonoBehaviour
{
    public float speed = 15;
    private float topLimit = -100f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += new Vector3(-speed * Time.deltaTime, 0, 0);
        if (topLimit > transform.position.x)
        {
            Destroy(gameObject);
            Debug.Log("Destroyed");
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            Debug.Log("Touching");
            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }
}
