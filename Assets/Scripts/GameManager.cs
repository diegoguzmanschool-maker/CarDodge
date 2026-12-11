using System;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;
using DG.Tweening;

public class GameManager : MonoBehaviour
{
    // Road Properties; Object, Position, and Obstacles
    public GameObject roadPrefab;
    private Vector3 spawnPosRoad = new Vector3(-56.3f, 0, 0);

    public GameObject[] obstacles = new GameObject[2];
    public int obstacleTimeOut = 2;

    // UI Components
    public GameObject mainMenu;
    public GameObject GameOverMenu;
    public GameObject ShopMenu;

    public TMP_Text pointsShopText;
    public TMP_Text[] btnText = new TMP_Text[3];

    public GameObject GamePlayUI;
    public TMP_Text pointsText;
    public TMP_Text livesText;

    // Car Components
    public GameObject[] carArray = new GameObject[3];
    public GameObject selectedCar;
    public bool[] carsPurchased = new bool[3];
    public int carSelectedIndex = 1;
    public CarBehavior carBehavior;

    // Points
    // Encapsulation Presented Here
    public static int points { get; private set; }

    //Lives Enable
    public bool livesEnable = false;

    public bool isGameOver = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        carsPurchased[0] = true;
        Time.timeScale = 0;
        selectedCar = carArray[0];
    }

    // Update is called once per frame
    void Update()
    {
        ScoreObstacleConditional();
    }

    public String CheckLivesFeature(int lives)
    {
        if (livesEnable)
        {
            return "Lives: " + lives.ToString();
        }
        else
        {
            return "Lives: 0";
        }
    }

    public void SpawnPlatform()
    {
        Instantiate(roadPrefab, spawnPosRoad, Quaternion.identity);
    } //spn differ bet diff - $ cars - more chance of more poinys

    // Abstract Presented Here (And every other functions)
    public void ScoreObstacleConditional()
    {
        GameObject[] obstacles = GameObject.FindGameObjectsWithTag("Obstacle");

        foreach (GameObject obstacle in obstacles)
        {
            if (obstacle.transform.position.x > 16)
            {
                points += 100;
                pointsText.text = "Points: " + points.ToString();
                pointsShopText.text = "Points: " + points.ToString();
                Destroy(obstacle);
            }
        }
    }

    public void PlayBtn()
    {
        mainMenu.SetActive(false);
        GameOverMenu.SetActive(false);
        GamePlayUI.SetActive(true);
        Time.timeScale = 1.0f;
        livesText.text = CheckLivesFeature(3);
        isGameOver = false;
    }

    public void ShopBtn()
    {
        mainMenu.SetActive(false);
        GameOverMenu.SetActive(false);
        ShopMenu.SetActive(true);
        GamePlayUI.SetActive(false);

        RefreshPoints();
    }

    public void BackBtn()
    {
        ShopMenu.SetActive(false);
        mainMenu.SetActive(true);
        GamePlayUI.SetActive(true);
    }

    public void MainMenuBtn()
    {
        GameOverMenu.SetActive(false);
        mainMenu.SetActive(true);
        GamePlayUI.SetActive(false);
    }

    public void GameOver()
    {
        GameOverMenu.SetActive(true);
        GameObject[] obstaclesObjects = GameObject.FindGameObjectsWithTag("Obstacle");
        selectedCar.transform.DOKill();
        Vector3 newPos = new Vector3(0, 0, 3.5f);
        //Debug.Log(newPos);
        selectedCar.transform.position = newPos;
        Debug.Log(selectedCar.transform.position);
        foreach (GameObject obstacle in obstaclesObjects)
        {
            Destroy(obstacle);
        }

        GameObject[] projectiles = GameObject.FindGameObjectsWithTag("Projectiles");
        foreach (GameObject projectile in projectiles)
        {
            Destroy(projectile);
        }

        isGameOver = true;

        Time.timeScale = 0f;
    }

    public void OnSelectFirst()
    {
        RefreshCarSelection(0);
    }

    public void OnBuySelectSecond()
    {
        OnBuySelectCar(10, 1, 1);
        livesText.text = "Lives: 3";
    }

    public void OnBuySelectThird()
    {
        OnBuySelectCar(25, 2, 2);
    }

    public void OnBuySelectCar( int pointsDeduction, int carAssignment, int carPurchaseConditionalIndex)
    {
        if(points >= pointsDeduction && !carsPurchased[carPurchaseConditionalIndex])
        {
            RefreshPoints(10);
            //carSelectedIndex = carAssignment;
            RefreshCarSelection(carAssignment);
            carsPurchased[carPurchaseConditionalIndex] = true;
            Debug.Log("Car " + carPurchaseConditionalIndex + ": " + carsPurchased[carPurchaseConditionalIndex]);

        } else if (!carsPurchased[carPurchaseConditionalIndex])
        {
            Debug.Log("Not Enough Points!");
        } 
        else
        {
            RefreshCarSelection(carAssignment);
        }
    }

    // Polymorphism Presented Here
    private void RefreshPoints()
    {
        pointsShopText.text = "Points: " + points.ToString();
        pointsText.text = "Points: " + points.ToString();
    }

    // Polymorphism Presented Here
    private void RefreshPoints(int pointsDeduction)
    {
        points -= pointsDeduction;
        pointsShopText.text = "Points: " + points.ToString();
        pointsText.text = "Points: " + points.ToString();
    }

    private void RefreshCarSelection(int carAssignment)
    {
        GameObject currentCarSelection = GameObject.FindGameObjectWithTag("Car");

        Destroy(currentCarSelection);
        selectedCar = carArray[carAssignment];

        Vector3 carSpawn = new Vector3(0, 0, -3.5f);
        Instantiate(selectedCar, carSpawn, Quaternion.Euler(0, -90, 0));

        for (int i = 0; i < btnText.Length; i++)
        {
            if (carsPurchased[i])
            {
                btnText[i].text = "Select";
            } 
            else
            {
                btnText[i].text = "Buy";
            }
        }
        btnText[carAssignment].text = "Selected";
    }
}
