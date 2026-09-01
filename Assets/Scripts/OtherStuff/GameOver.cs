using UnityEngine;
using System.Collections;

public class GameOver : MonoBehaviour
{
    [SerializeField] private HitPoints _hitPoints;
    [SerializeField] private float _gameOverTimer;
    [SerializeField] private GameObject _backGroundScreen;
    [SerializeField] private GameObject _gameOverScreen;
    
    public void GameOverStart()
    {        
            StartCoroutine(EndGame());                   
    }

    private IEnumerator EndGame()
    {
        Debug.Log("EndGame");
        yield return new WaitForSecondsRealtime(_gameOverTimer);
        GameOverScreen();
    }

    private void GameOverScreen()
    {
        Time.timeScale = 0f;
        _backGroundScreen.SetActive(false);
        _gameOverScreen.SetActive(true);
    }
}
