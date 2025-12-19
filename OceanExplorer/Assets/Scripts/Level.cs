using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Level : MonoBehaviour
{
    [SerializeField] float delayInSeconds = 2f;

    Player player;
    PointGiverSpawner spawner;

    bool isGameOver = false;
    bool levelComplete = false;

    void Start()
    {
        player = FindFirstObjectByType<Player>();
        spawner = FindFirstObjectByType<PointGiverSpawner>();
    }

    void Update()
    {
        // GAME OVER CHECK
        if (player != null && player.GetHealth() <= 0 && !isGameOver)
        {
            isGameOver = true;
            LoadGameOver();
        }

        // LEVEL COMPLETE CHECK
        if (spawner != null && spawner.spawnedCount >= 10 && !levelComplete)
        {
            levelComplete = true;
            LoadLevel2();
        }
    }

    IEnumerator WaitAndLoad(string sceneName)
    {
        yield return new WaitForSeconds(delayInSeconds);
        SceneManager.LoadScene(sceneName);
    }

    public void LoadStartMenu()
    {
        SceneManager.LoadScene(0);
    }

    public void LoadGame()
    {
        SceneManager.LoadScene("Level 1");
        FindFirstObjectByType<GameSession>().ResetGameSession();
    }

    public void LoadGameOver()
    {
        StartCoroutine(WaitAndLoad("Game Over"));
    }

    public void LoadLevel2()
    {
        StartCoroutine(WaitAndLoad("Level 2"));
    }

    public void QuitGame()
    {
        Application.Quit();
        print("Quit Game");
        EditorApplication.isPlaying = false;
    }
}
