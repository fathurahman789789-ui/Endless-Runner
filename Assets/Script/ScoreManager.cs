using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;
    public TMP_Text coinText;

    private int coins = 0;

    void Awake()
    {
        instance = this;
        coinText.text = "Koin: 0";
    }

    public void AddCoin()
    {
        coins++;
        coinText.text = "Koin: " + coins;
    }
}