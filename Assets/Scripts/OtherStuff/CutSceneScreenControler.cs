using UnityEngine;
using System.Collections;

public class CutSceneScreenControler : MonoBehaviour
{
    [SerializeField] GameObject[] _textClouds;
    [SerializeField] private Animator _animator;
    [SerializeField] private float nextTextDelay;
 

    public void CutSceneBegins()
    {
        _animator.SetTrigger("Start");
        StartCoroutine(TextChanger());        
    }

    private IEnumerator TextChanger()
    {
        foreach (GameObject text in _textClouds)
        {
            text.SetActive(true);
            yield return new WaitForSeconds(nextTextDelay);
            text.SetActive(false);
        }
    }
}
