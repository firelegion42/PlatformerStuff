using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class FinishLevel : MonoBehaviour
{
    [SerializeField] private UIcontroller _uiControl;
    [SerializeField] private HitPoints _hp;
    [SerializeField] private int _enemyPoints;
    [SerializeField] private int _bonusPoints;
    [SerializeField] private int _healthPoints;
    [SerializeField] private Text _results;
    [SerializeField] private Text _currentResult;

    private int _bonusNumber;
    private int _enemiesNumber;
    private int enemiesResult;
    private int bonusResult;
    private int healthResult;


    private void Start()
    {
        bonusResult = _bonusNumber * _bonusPoints;
        enemiesResult = _enemyPoints * _enemiesNumber;
        healthResult = _healthPoints * _healthPoints;
        int _currentResult = bonusResult + enemiesResult + healthResult;
    }
    private void Update()
    {
        _currentResult.text = _currentResult.ToString();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        _uiControl.FinishLevel();
        FinishLevelText();
    }

    public void AddKillNumber()
    {
        _enemiesNumber++;
    }

    public void AddBonusNumber()
    {
        _bonusNumber++;
    }

    

    private void FinishLevelText()
    { 

        _results.text = "Убито врагов " + _enemiesNumber + " X " + _enemyPoints + " = " + enemiesResult + "\n" +
                        "Подобрано бонусов " + _bonusNumber + " X " + _bonusPoints + " = " + bonusResult + "\n" +
                        "Осталось здоровья " + _hp.CurrentHealth + " X " + _healthPoints + " = " + healthResult;                        ;
    }
}
