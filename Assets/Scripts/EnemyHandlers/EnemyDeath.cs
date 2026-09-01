using UnityEngine;

public class EnemyDeath : MonoBehaviour
{
    [SerializeField] private FinishLevel _levelFinish;

    private void Death()
    {
        if (_levelFinish != null)
        {
            _levelFinish.AddKillNumber();
        }
    }     
}
