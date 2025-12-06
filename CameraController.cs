using System;
using System.Collections;
using System.Linq;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Camera enemyCamera;
    [SerializeField] private Camera cameraAnimation;
    [SerializeField] private Animator animator;

    public static event Action OnGameIntroEnd;

    private void OnEnable()
    {
        BattleManager.OnGameStarted += StartBattle;
        BattleManager.OnGameEndEvent += ResetCamera;
    }

    private void OnDisable()
    {
        BattleManager.OnGameStarted -= StartBattle;
        BattleManager.OnGameEndEvent -= ResetCamera;
    }

    private void StartBattle()
    {
        StartCoroutine(SwitchToBattleCamera());
        Debug.Log("Start Battle Camera Coroutine");
    }

    private IEnumerator SwitchToBattleCamera()
    {

        animator.SetTrigger("StartIntro");
        var clip = animator.runtimeAnimatorController.animationClips.First(c => c.name == "Anim_IntroCamera");
        yield return new WaitForSeconds(clip.length);

        Debug.Log("TRIGGER Battle");
        animator.SetTrigger("Battle");
        var battleClip = animator.runtimeAnimatorController.animationClips.First(c => c.name == "Anim_BattleCamera");
        yield return new WaitForSeconds(battleClip.length);

        enemyCamera.enabled = true;
        cameraAnimation.enabled = false;

        OnGameIntroEnd?.Invoke();
    }

    private void ResetCamera()
    {
        playerCamera.enabled = true;
        enemyCamera.enabled = false;
        cameraAnimation.enabled = true;
    }   


}


