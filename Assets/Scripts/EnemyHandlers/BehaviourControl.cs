using System.Collections.Generic;
using UnityEngine;

public class BehaviourControl : ControlHandler
{
   private EnemyHandler _activeBehaviour;

    [SerializeField] private List<EnemyHandler> _behaviours;

    private void Awake()
    {
        _behaviours = new List<EnemyHandler>(GetComponents<EnemyHandler>());

        foreach (var behaviour in _behaviours)
        {
            behaviour.Init(this);
        }
    }
    public override void DecideAction()
    {
        MoveDirection = Vector2.zero;

        float maxUtility = 0;
        EnemyHandler targetBehaviour = null;

        foreach (var behaviour in _behaviours)
        {
            var utility = behaviour.Evaluate();
            if (maxUtility < utility)
            {
                Debug.Log(behaviour.name);
                maxUtility = utility;
                targetBehaviour = behaviour;
            }
        }
        _activeBehaviour = targetBehaviour;
        _activeBehaviour.Execute();
    }
}
