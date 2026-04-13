using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public static bool gameOver;
    public GameObject gameOverPanel;
    void Start()
    {
        gameOver = false;
        gameOverPanel.SetActive(false);
    }
    void Update()
    {
        if(gameOver)
        {
            Debug.Log("GameOver triggered!");
            Time.timeScale = 0f;
            gameOverPanel.SetActive(true);
        }
    }
}
