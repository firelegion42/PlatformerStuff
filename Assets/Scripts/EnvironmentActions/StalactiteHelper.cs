using UnityEngine;

public class StalactiteHelper : MonoBehaviour
{
    [SerializeField] private StalactiteFalling _stalactiteControl;

    private void TriggerParent()
    {
        if(_stalactiteControl != null)
        {
            _stalactiteControl.StalactiteCreation();
        }
    }
}
