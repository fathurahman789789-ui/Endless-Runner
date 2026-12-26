using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public PlayerMovement playerMovement;
    public GameObject gameOverText;

    private bool isGameOver = false;

    void Awake()
    {
        instance = this;
    }

    void Update()
    {
        if (isGameOver && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            
        }
    }

    public void GameOver()
    {
        isGameOver = true;
        playerMovement.animator.SetTrigger("Crash");
        playerMovement.enabled = false;
        gameOverText.SetActive(true);

        ScoreManager.instance.SaveHighScore();
        
    }
}