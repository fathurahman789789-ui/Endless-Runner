using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;
    public TMP_Text coinText;
    public TMP_Text distanceText;
    public TMP_Text highScoreText;
    public Transform player;

    
    private int distance = 0;
    private int highScore = 0;

    private int coins = 0;
    private float startZ;

    void Awake()
    {
        instance = this;
        coinText.text = "Koin: 0";
    }

    void Start()
    {
        startZ = player.position.z;
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        highScoreText.text = "Rekor: " + highScore + " m";
    }

    void Update()
    {
        distance = Mathf.FloorToInt(player.position.z - startZ);
        distanceText.text = "Jarak: " + distance + " m";
    }

    public void SaveHighScore()
    {
        if (distance > highScore)
        {
            highScore = distance;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
            highScoreText.text = "Rekor Baru: " + highScore + " m";
        }
    }

    public void AddCoin()
    {
        coins++;
        coinText.text = "Koin: " + coins;
    }
}