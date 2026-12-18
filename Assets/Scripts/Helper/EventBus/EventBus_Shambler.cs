using UnityEngine;
using UnityEngine.Events;
using RotaryHeart.Lib.SerializableDictionary;
using DG.Tweening;
using System.Collections;
using UnityEngine.AI;

public class EventBus_Shambler : EventBus
{
    [SerializeField] Status status;
    [SerializeField] Animator animator;
    [SerializeField] CharacterController characterController;
    [SerializeField] NavMeshAgent agent;
    [SerializeField] AttackDB_SO attackDB;
    [SerializeField] BHV_EnemyVision vision;
    [SerializeField] float tackleDuration = 0.5f;
    [SerializeField] float tackleStopDistance = 1f;
    //[SerializeField] AnimationCurve tackleLerpCurve;
    [SerializeField] SerializableDictionaryBase<EventId, UnityEvent> eventContainer;

    [Header("Debug")]
    [SerializeField] bool logEvents = false;
    [SerializeField] float tackleTime = 0f;
    [SerializeField] LateUpdateUtil lateUpdateUtil;
    [SerializeField] Vector3 startPos;
    [SerializeField] Vector3 lungeVelocity;
    [SerializeField] bool isLunging;

    [System.Serializable]
    public enum EventId
    {
        None,
        EnableHitbox,
        DisableHitbox,
        Reset,
        EnableTracking,
        DisableTracking,
        StartLunge,
        EndLunge,
        EnableTackleHitbox,
        DisableTackleHitbox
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
        Vector3 targetPos = vision.StalkTarget.position + (transform.position - vision.StalkTarget.position).normalized * tackleStopDistance;
        lungeVelocity = new Vector3(
            targetPos.x / tackleDuration - transform.position.x / tackleDuration,
            0, //vision.StalkTarget.position.y / tackleDuration - transform.position.y / tackleDuration,
            targetPos.z / tackleDuration - transform.position.z / tackleDuration);

        Logger.LogMessage($"{lungeVelocity}");
    }

    public void LungeLerp()
    {
        Logger.LogMessage($"Velocity: {lungeVelocity} * {Time.deltaTime} : {lungeVelocity * Time.deltaTime}");
        transform.Translate(lungeVelocity * Time.deltaTime, Space.World);
    }

    private void OnAnimatorMove()
    {
        if (isLunging)
        {
            LungeLerp();
            return;
        }

        // Update position based on animation movement using navigation surface height
        Vector3 position = animator.rootPosition;
        position.y = agent.nextPosition.y;
        transform.position = position;
    }

    public void SetIsLunging(bool b)
    {
        isLunging = b;
    }

    //public void LungeToTarget()
    //{
    //    tackleTime = 0;
    //    startPos = transform.position;
    //    lateUpdateUtil.enabled = true;
    //}


    ////Set this in lateUpdateUtil's LateUpdate event 
    //public void LungeLerp()
    //{
    //    //transform.position = Vector3.Lerp(startPos, vision.StalkTarget.position, tackleLerpCurve.Evaluate(tackleTime / tackleDuration));
    //    //tackleTime += Time.deltaTime;

    //    //if (Vector3.Distance(transform.position, vision.StalkTarget.position) < tackleStopDistance || tackleTime > tackleDuration)
    //    //{
    //    //    lateUpdateUtil.enabled = false;
    //    //}

    //    if(tackleTime >= tackleDuration)
    //    {
    //        lateUpdateUtil.enabled = false;
    //    }
    //}

    //public void LungeToTarget()
    //{
    //    animator.enabled = false;

    //    StopAllCoroutines();
    //    StartCoroutine(TackleLerp());
    //}

    //IEnumerator TackleLerp()
    //{
    //    Logger.LogMessage("Started TackleLerp");
    //    Vector3 startPos = transform.position;
    //    animator.enabled = false;


    //    float time = 0;
    //    //while(time < tackleDuration)
    //    while(Vector3.Distance(transform.position, vision.StalkTarget.position) > tackleStopDistance)
    //    {
    //        yield return null;
    //        //transform.position = Vector3.Lerp(startPos, vision.StalkTarget.position + (startPos - vision.StalkTarget.position).normalized * tackleStopDistance, tackleLerpCurve.Evaluate(time / tackleTime));
    //        transform.position = Vector3.Lerp(startPos, vision.StalkTarget.position, tackleLerpCurve.Evaluate(time / tackleDuration));
    //        time += Time.deltaTime;
    //    }
    //    animator.enabled = true;
    //}
}