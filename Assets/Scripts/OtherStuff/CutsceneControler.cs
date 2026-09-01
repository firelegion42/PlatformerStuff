using UnityEngine;
using Unity.Cinemachine;
using System.Collections;
using UnityEngine.Events;

public class CutsceneControler : MonoBehaviour
{
    [SerializeField] private PlayerMovement _player;
    [SerializeField] private CinemachineCamera _playerCamera;
    [SerializeField] private CinemachineCamera _cutSceneCamera;
    [SerializeField] private GameObject _cutSceneScreen;
    [SerializeField] private GameObject _backGroundScreen;
    [SerializeField] private float _cutSceneTimer;
    [SerializeField] private UnityEvent _screenAnimation;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        StartCoroutine(StartCutScene());
    }
    private IEnumerator StartCutScene()
    {
        CutSceneBeggining();

        yield return new WaitForSeconds(_cutSceneTimer);

        CutSceneEnd();
    }
    private void CutSceneBeggining()
    {

        _backGroundScreen.SetActive(false);
        _cutSceneScreen.SetActive(true);
        _screenAnimation.Invoke();

        _player.enabled = false;

        _cutSceneCamera.Priority = 2;
    }
        
    private void CutSceneEnd()
    {
        _cutSceneCamera.Priority = 0;

        _player.enabled = true;

        _backGroundScreen.SetActive(true);
        _cutSceneScreen.SetActive(false);

        Destroy(gameObject);

    }



}
