using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Spawner References")]
    public CoinSpawner coinSpawner;
    public ZapperSpawner zapperSpawner;
    public RocketSpawner rocketSpawner;

    [Header("Coin State")]
    public int coinCount;
    public Text coinText;

    [Header("Distance Tracking")]
    public Player player;
    public Text distanceText;
    public Text bestDistanceText;
    private float distanceTraveled;
    private float bestDistance;
    private const string BEST_DISTANCE_KEY = "BestDistance";

    void Awake()
    {
        Instance = this;
        LoadBestDistance();
    }

    void Start()
    {
        InitializeSpawners();
        distanceTraveled = 0f;
        UpdateBestDistanceUI();
    }

    void Update()
    {
        coinText.text = coinCount.ToString();

        if (player != null)
        {
            distanceTraveled += player.forwardMovementSpeed * Time.deltaTime;
            if (distanceText != null)
            {
                distanceText.text = "Distance: " + Mathf.Floor(distanceTraveled).ToString() + " m";
            }

            if (distanceTraveled > bestDistance)
            {
                bestDistance = distanceTraveled;
                UpdateBestDistanceUI();
                SaveBestDistance();
            }
        }
    }

    private void LoadBestDistance()
    {
        bestDistance = PlayerPrefs.GetFloat(BEST_DISTANCE_KEY, 0.0f);
    }

    private void SaveBestDistance()
    {
        PlayerPrefs.SetFloat(BEST_DISTANCE_KEY, bestDistance);
        PlayerPrefs.Save();
    }

    private void UpdateBestDistanceUI()
    {
        if (bestDistanceText != null)
        {
            bestDistanceText.text = "Best: " + Mathf.Floor(bestDistance).ToString() + " m";
        }
    }

    private void InitializeSpawners()
    {
        if (coinSpawner == null || zapperSpawner == null || rocketSpawner == null)
        {
            Debug.LogWarning("One or more spawners not assigned to GameManager!");
            return;
        }
    }

    public void AddCoins(int amount)
    {
        coinCount += amount;
        Debug.Log("Added Coins: " + amount);
    }
    public void GameOver()
    {
        if (distanceTraveled > bestDistance)
        {
            bestDistance = distanceTraveled;
            SaveBestDistance();
        }
    }
    public void StartAllSpawners() { }
    public void StopAllSpawners() { }
}
