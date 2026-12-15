using UnityEngine;
using UnityEngine.Events;
using RotaryHeart.Lib.SerializableDictionary;

public class EventBus_Thea : EventBus
{
    [SerializeField] Animator animator;
    [SerializeField] SerializableDictionaryBase<EventId, UnityEvent> eventContainer;

    [Header("Debug")]
    [SerializeField] bool logEvents = false;

    [System.Serializable]
    public enum EventId
    {
        None,
        DisableMovement,
        EnableMovement,
        DisableThrow,
        EnableThrow,
        DisableInputs,
        EnableInputs,
        SwordAppear,
        SwordDisappear,
        CanCancel,
        ThrowItem,
        SwordHitboxActive,
        SwordHitboxInactive,
        EnableAnimatorRootMotion,
        DisableAnimatorRootMotion,
        EnableSwapItem,
        DisableSwapItem,
        UseCurrentItem,
        SpawnTorch,
        LightTorch
    }

    public UnityEvent GetEvent(EventId id)
    {
        return eventContainer.ContainsKey(id) ? eventContainer[id] : null;
    }

    public void InvokeEvent(EventId id)
    {
        if(logEvents) Logger.LogMessage($"Invoking <color=yellow>{id}</color> from <color=cyan>{this}</color> located on <color=cyan>{this.name}</color>");

        if(eventContainer.ContainsKey(id))
        {
            eventContainer[id]?.Invoke();
        }
    }

    public void SetHitstunAnimParameter(float f)
    {
        animator.SetFloat("HitstunAnim", f);
    }

    public void SetCanCancel(bool b)
    {
        animator.SetBool("CanCancel", b);
    }

    public void ResetAnimParams()
    {
        animator.SetFloat("HitstunAnim", 0);
        animator.SetInteger("Step", 0);
        animator.SetBool("CanCancel", false);
    }
}