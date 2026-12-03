using UnityEngine;
using UnityEngine.Events;
using RotaryHeart.Lib.SerializableDictionary;
using DG.Tweening;
using System.Collections;

public class EventBus_Shambler : EventBus
{
    [SerializeField] Status status;
    [SerializeField] Animator animator;
    [SerializeField] AttackDB_SO attackDB;
    [SerializeField] BHV_EnemyVision vision;
    [SerializeField] float tackleTime = 0.5f;
    [SerializeField] AnimationCurve tackleLerpCurve;
    [SerializeField] SerializableDictionaryBase<EventId, UnityEvent> eventContainer;

    [Header("Debug")]
    [SerializeField] bool logEvents = false;

    [System.Serializable]
    public enum EventId
    {
        None,
        EnableHitbox,
        DisableHitbox,
        Reset
    }

    public UnityEvent GetEvent(EventId id)
    {
        return eventContainer.ContainsKey(id) ? eventContainer[id] : null;
    }

    public void InvokeEvent(EventId id)
    {
        if (logEvents) Logger.LogMessage($"Invoking <color=yellow>{id}</color> from <color=cyan>{this}</color> located on <color=cyan>{this.name}</color>");

        if (eventContainer.ContainsKey(id))
        {
            eventContainer[id]?.Invoke();
        }
    }

    public void SetHitstunAnimParameter(float f)
    {
        animator.SetFloat("HitstunAnim", f);
    }

    public void Reset()
    {
        animator.SetFloat("HitstunAnim", 0);
        animator.SetInteger("AttackAnimID", 0);
    }

    public void FetchAttackData(Hurtbox hurtbox)
    {
        var a = animator.GetCurrentAnimatorClipInfo(0)[0].clip.name;
        Hitbox.Args args = attackDB.GetArgsByName(a);

        if (args != null)
            hurtbox.PostOnHurt(status.GenerateHbArgs(args));
    }

    public void LungeToTarget()
    {
        animator.enabled = false;
        transform.DOMove(vision.StalkTarget.position, tackleTime).OnComplete(() => animator.enabled = true);

        //StartCoroutine(TackleLerp());
    }

    IEnumerator TackleLerp()
    {
        Logger.LogMessage("Started TackleLerp");
        animator.enabled = false;
        float time = 0;
        while(time < tackleTime)
        {
            yield return new WaitForSeconds(Time.deltaTime);
            time += Time.deltaTime;
            transform.position = Vector3.Lerp(transform.position, vision.StalkTarget.position, tackleTime);
        }
        animator.enabled = true;
    }
}