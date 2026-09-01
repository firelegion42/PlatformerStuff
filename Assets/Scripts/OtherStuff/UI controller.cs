using UnityEngine;
using UnityEngine.SceneManagement;

public class UIcontroller : MonoBehaviour
{
    private int sceneIndex;
    private int nextScene;

    private Scene currentScene;
    

    [SerializeField] private GameObject _pauseScreen;
    [SerializeField] private GameObject _backgroundScreen;
    [SerializeField] private GameObject _gameOverScreen;
    [SerializeField] private GameObject _levelFinishScreen;

    private void Start()
    {
        currentScene = SceneManager.GetActiveScene();

        nextScene = SceneManager.GetActiveScene().buildIndex + 1;
    }
    public void SceneLoad(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }

    public void NextSceneLoad()
    {
        Time.timeScale = 1f;
        if(nextScene > 6)
        {
            _gameOverScreen.SetActive(true);
            _backgroundScreen.SetActive(false);
        }
        SceneManager.LoadScene(nextScene);
    }
   
    public void MainMenuExit()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
    public void PauseScreen()
    {
        _backgroundScreen.SetActive(false);
        _pauseScreen.SetActive(true);
        Time.timeScale = 0f;
    }
    public void Resume()
    {
        _backgroundScreen.SetActive(true);
        _pauseScreen.SetActive(false);
        Time.timeScale = 1f;
    }
    public void GameOverScreen()
    {
        _backgroundScreen.SetActive(false);
        _gameOverScreen.SetActive(true);
    }
    public void Restart()
    {
        SceneManager.LoadScene(currentScene.name);
        Time.timeScale = 1f;
    }

    public void FinishLevel()
    {
        Time.timeScale = 0f;
        _backgroundScreen.SetActive(false);
        _levelFinishScreen.SetActive(true);
    }
}
