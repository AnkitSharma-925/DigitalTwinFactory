using UnityEngine;

public class FactoryAnimator : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] string triggerName = "TriggerRoof";

    public void ToggleAnimation()
    {
        animator.SetTrigger(Animator.StringToHash(triggerName));
    }
}
