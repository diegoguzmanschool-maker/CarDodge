using UnityEngine;

// Inheritance Presented Here
public class Car3Behavior : CarBehavior
{
    private GameObject projectilePrefab;

    protected override void Start()
    {
        base.Start();
        projectilePrefab = Resources.Load<GameObject>("Prefabs/Projectile");
        Debug.Log(projectilePrefab.name);
    }

    protected override void Update()
    {
        base.Update();
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (!gameManager.isGameOver)
            {
                Vector3 carPos = transform.position;
                Instantiate(projectilePrefab, carPos, Quaternion.identity);
            }
        }
    }

}