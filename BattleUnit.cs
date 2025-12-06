using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class BattleUnit : MonoBehaviour
{
    private RuntimeStats stats;
    [SerializeField] private Animator animator;

    public void PlayAttack()
    {
        Debug.Log($"Анимация атаки");
    }

    public void PlayHit()
    {
        animator.SetTrigger("Hit");
        Debug.Log($"Анимация получения урона");
    }

    public void PlayDeath()
    {
        Debug.Log($"Анимация смерти");
    }

    public void PlayBuff()
    {
        animator.SetTrigger("Buff");
    }


    public void Init(RuntimeStats runtimeStats)
    {
        stats = runtimeStats;
    }

    public void Die()
    {
       Debug.Log($"Удаление фигурки {stats.Config.name}");
        Destroy(gameObject);
    }
}
