using UnityEngine;

public abstract class EnemyHandler : MonoBehaviour, IBehaviour
{
    protected EnemyData _enemy;
    protected BehaviourControl _enemyBrain;
    protected GlobalControler _globalControler;

    public void Awake()
    {
        _enemy = GetComponent<EnemyData>();
        _globalControler = GetComponent<GlobalControler>();
    }

    public void Init(BehaviourControl brain)
    {
        _enemyBrain = brain ;
    }
    public abstract float Evaluate();

    public abstract void Execute();
}
