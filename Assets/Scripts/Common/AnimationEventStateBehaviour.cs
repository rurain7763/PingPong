using UnityEngine;

public class AnimationEventStateBehaviour : StateMachineBehaviour
{
    [Range(0f, 1f)] public float triggerTime;
    public string eventName;

    AnimationEventReciever eventReciever;

    float prevTime;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        eventReciever = animator.GetComponent<AnimationEventReciever>();
        prevTime = 0f;
    }

    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        float normalizedTime = stateInfo.normalizedTime % 1f;

        if (prevTime <= triggerTime && normalizedTime >= triggerTime)
        {
            eventReciever?.NotifyEvent(eventName);
        }

        prevTime = normalizedTime;
    }
}