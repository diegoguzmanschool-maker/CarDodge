using TMPro;
using UnityEngine;

// Inheritance Presented Here
public class Car2Behavior : CarBehavior
{
    public int lives { get; private set; } = 3;
    public TMP_Text livesText;
    public GameObject livesUI;

    protected override void Start()
    {
        base.Start();
        gameManager.livesEnable = true;
    }

    protected override void GameOverConditional(Collision collision)
    {

        if (collision.gameObject.CompareTag("Obstacle"))
        {
            if (lives > 1)
            {
                livesText = GameObject.FindWithTag("LivesText").GetComponent<TMP_Text>();

                Destroy(collision.gameObject);
                lives--;

                livesText.text = "Lives: " + lives;
            }
            else
            {
                gameManager.GameOver();
                lives = 3;
                livesText.text = "Lives: " + lives;
            }
        }
    }
}
