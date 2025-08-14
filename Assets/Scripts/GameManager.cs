using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI messageText;
    public TextMeshProUGUI timerText;
    public GameObject player;
    public Button EndGameButton;
    public GameObject Enemy;

    public float startTimerAmount = 3;
    private float startTimer;

    public float gameTimerAmount = 60;
    private float gameTimer;

    public enum GameState
    {
        Start,
        Playing,
        GameOver,
        Win
    }
    private GameState gameState;
    public GameState State { get { return gameState; } }

    public void Awake()
    {
        gameState = GameState.GameOver;
    }

    void Start()
    {
        gameState = GameState.Start;
        player.SetActive(false);
        EndGameButton.gameObject.SetActive(false);
        startTimer = startTimerAmount;
        messageText.text = "Press Enter to Start";
        timerText.text = "";
    }
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyUp(KeyCode.Escape))
        {
            Application.Quit();
        }

        switch (gameState)
        {
            case GameState.Start:
                GameStateStart();
                break;
            case GameState.Playing:
                GameStatePlaying();
                break;
            case GameState.GameOver:
                GameStateGameOver();
                break;
            case GameState.Win:
                GameStateWin();
                break;
        }
    }

    private void GameStateStart()
    {

        startTimer -= Time.deltaTime;

        messageText.text = "Goal: Kick The Baby \n Get Ready " + (int)(startTimer + 1);
        if (startTimer < 0)
        {
            messageText.text = "";
            gameState = GameState.Playing;
            gameTimer = gameTimerAmount;
            startTimer = startTimerAmount;
            player.SetActive(true);
        }
    }

    private void GameStatePlaying()
    {
        gameTimer -= Time.deltaTime;
        int seconds = Mathf.RoundToInt(gameTimer);
        timerText.text = string.Format("Time: {0:D2}:{1:D2}", (seconds / 60), (seconds % 60));

        if (gameTimer <= 0)
        {
            messageText.text = "Game Over!";
            gameState = GameState.GameOver;
            player.SetActive(false);
        }

        float Win = Enemy.transform.position.y;
        if (Win <= 0f)
        {
            gameState = GameState.Win;
        }
    }

    private void GameStateGameOver()
    {
        messageText.text = "Game Over You Lose\n Exit to Restart";
    }

    private void GameStateWin()
    {
        messageText.text = "You Win";
        player.SetActive(false);
    }
}
