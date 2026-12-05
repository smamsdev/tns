using System.Collections;
using UnityEngine;

public class CustomAnimationOverrideBasic : ToTrigger
{
    public Animator animator;
    [SerializeField] private AnimationClip animationToOverride;
    [SerializeField] private AnimationClip customAnimation;

    private AnimatorOverrideController overrideController;

    private void Awake()
    {
        overrideController = new AnimatorOverrideController(animator.runtimeAnimatorController);
    }

    public override IEnumerator TriggerFunction()
    {
        overrideController[animationToOverride] = customAnimation;
        animator.runtimeAnimatorController = overrideController;

        animator.Play("Custom", 0, 0f);

        yield return null;
    }
}