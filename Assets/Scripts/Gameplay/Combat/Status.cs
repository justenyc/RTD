using System.Linq;
using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Hurtbox))]
public class Status : MonoBehaviour
{
    [Header("References")]
    [Tooltip("The StatProfile which this Actor will use as a foundation to calculate its stats per level")]
    [SerializeField] BaseStatProfile baseStatProfile;
    [SerializeField] Renderer m_renderer;

    [Header("Dynamic Stats")]
    [SerializeField] float m_currentHealth;
    [SerializeField] float m_currentStance = 100f;


    [Header("Static Stats")]
    [SerializeField] int m_level = 1;
    [SerializeField] float m_maxHealth;
    [SerializeField] float m_physDef;
    [SerializeField] float m_elemDef;
    [SerializeField] float m_physAtk;
    [SerializeField] float m_elemAtk;
    [SerializeField] float m_stanceRecovCD;
    [SerializeField] float m_stanceRecovSpeed;
    [SerializeField] float m_stanceThreshLight;
    [SerializeField] float m_stanceThreshMedium;
    [SerializeField] float m_stanceThreshHeavy;
    [SerializeField] float m_stanceThreshKnockdown;

    [Header("Debug")]
    [SerializeField] bool m_canStanceRecover;
    [SerializeField] float m_stanceRecoverCdTime;

    // For when we want other stuff other than the character's stats to affect damage. IE) Equipment, buffs, etc.
    [SerializeField] float m_physAtkScl = 1;
    [SerializeField] float m_elemAtkScl = 1;

    public int Level => m_level;
    public float MaxHealth => m_maxHealth;
    public float CurrentHealth => m_currentHealth;
    public float CurrentStance => m_currentStance;
    public float PhysDef => m_physDef;
    public float ElemDef => m_elemDef;
    public float PhysAtk => m_physAtk;
    public float ElemAtk => m_elemAtk;
    public Renderer Renderer => m_renderer;

    public UnityEvent HealthHitZero;
    public UnityEvent<Hitbox.Args> DeliverHitboxArgs;
    public UnityEvent<Status> CurrentHealthChanged;
    public UnityEvent StanceThreshLightEvent;
    public UnityEvent StanceThreshMedEvent;
    public UnityEvent StanceThreshHeavyEvent;
    public UnityEvent StanceThreshKnockdownEvent;

    void Awake()
    {
        CalculateStats();
        m_currentHealth = m_maxHealth;
    }

    public void CalculateStats()
    {
        m_maxHealth = baseStatProfile.BaseHp * (1 + baseStatProfile.Constitution / 100 * m_level);

        //m_currentHealth = m_maxHealth;

        m_physDef = baseStatProfile.PhysDef * (1 + baseStatProfile.Toughness / 100 * m_level);

        m_elemDef = baseStatProfile.ElemDef * (1 + baseStatProfile.Spirit / 100 * m_level);

        m_physAtk = baseStatProfile.PhysAtk * (1 + baseStatProfile.Strength / 100 * m_level);

        m_elemAtk = baseStatProfile.ElemAtk * (1 + baseStatProfile.Mysticism / 100 * m_level);

        m_currentStance = baseStatProfile.BaseStance;
        
        m_stanceRecovCD = baseStatProfile.StanceRecoverCd;

        m_stanceRecovSpeed = baseStatProfile.StanceRecovSpeed;

        m_stanceThreshLight = baseStatProfile.StanceThresholdLight;

        m_stanceThreshMedium = baseStatProfile.StanceThresholdMedium;

        m_stanceThreshHeavy = baseStatProfile.StanceThresholdHeavy;

        m_stanceThreshKnockdown = baseStatProfile.StanceThresholdKnockdown;
    }

    public void ChangeMaxHealth(float value)
    {
        m_maxHealth = Mathf.Clamp(m_maxHealth + value, 100, 9999);
    }

    public void ChangeCurrentHealth(float value)
    {
        m_currentHealth = Mathf.Clamp(m_currentHealth + value, 0, m_maxHealth);

        //If value is positive then apply healing VFX;
        if (value > 0 && m_renderer != null)
        {
            DB_SO.instance.statusEffectsSO.ApplyEffect(Status_Effects.StatusEffect.Heal, m_renderer);
        }

        if (CurrentHealthChanged != null)
        {
            CurrentHealthChanged.Invoke(this);
        }

        if (m_currentHealth <= 0)
        {
            if (HealthHitZero != null)
            {
                HealthHitZero.Invoke();
            }
        }
    }

    /// <summary>
    /// To use when the actor attached to this component is the one RECEIVING damage
    /// </summary>
    /// <param name="args">The Hitbox Args being received to calcuate damage against</param>
    public void TakeDamage(Hitbox.Args args)
    {
        float damageCalculation;
        bool physicalDamageType = args.damageType == Hitbox.DamageType.Blunt || args.damageType == Hitbox.DamageType.Slash;
        float defenseCheck = physicalDamageType ? m_physDef : m_elemDef;

        damageCalculation = args.power * (1 - defenseCheck / (defenseCheck + 11)); //Thanks Wyatt Cheng! See (https://www.youtube.com/shorts/HecTqtkoWyg)
        damageCalculation = Mathf.Clamp(damageCalculation, 0, damageCalculation);

        DB_SO.instance.statusEffectsSO.ApplyEffect(args, this.gameObject);

        Logger.LogMessage($"{gameObject.name} received <color=red>{damageCalculation}</color> damage");
        ChangeCurrentHealth(-damageCalculation);
        ChangeCurrentStance(m_currentStance - args.knockback);
    }

    public void TakeDamage(float amount)
    {
        ChangeCurrentHealth(-amount);
    }

    public void ChangeCurrentStance(float amount)
    {
        this.StopAllCoroutines();
        m_currentStance = amount;

        var hsThresh = new (float MaxThreshold, UnityEvent Execute)[]
        {
            (m_stanceThreshKnockdown, StanceThreshKnockdownEvent),
            (m_stanceThreshHeavy, StanceThreshHeavyEvent),
            (m_stanceThreshMedium, StanceThreshMedEvent),
            (m_stanceThreshLight, StanceThreshLightEvent),
        };

        hsThresh.FirstOrDefault(r => m_currentStance <= r.MaxThreshold).Execute?.Invoke();
        StartCoroutine(DelayBeforeStanceRecover(m_stanceRecovCD));
    }

    IEnumerator DelayBeforeStanceRecover(float delayTime)
    {
        //Logger.LogMessage("Delay Started");
        m_canStanceRecover = false;
        m_stanceRecoverCdTime = 0;

        while (m_stanceRecoverCdTime < m_stanceRecovCD)
        {
            yield return new WaitForSeconds(Time.deltaTime);
            m_stanceRecoverCdTime += Time.deltaTime;
        }
        
        m_canStanceRecover = true;
        StartCoroutine(RecoverStance());
    }

    IEnumerator RecoverStance()
    {
        //Logger.LogMessage("Recov stance started");
        while (m_canStanceRecover && m_currentStance < baseStatProfile.BaseStance)
        {
            yield return new WaitForSeconds(Time.deltaTime);
            m_currentStance += m_stanceRecovSpeed * Time.deltaTime;
            m_currentStance = Mathf.Clamp(m_currentStance, 0, baseStatProfile.BaseStance);
        }
    }

    // Currently just for debugging. Don't use for anything else
    public void DealDamageDefault(Hurtbox hurtbox)
    {
        Hitbox.Args args = new Hitbox.ArgsBuilder()
            .WithDamageType(Hitbox.DamageType.Blunt)
            .WithPower(10)
            .Build();
        hurtbox.PostOnHurt(GenerateHbArgs(args));
    }

    public void GenericDie(GameObject go)
    {
        HealthHitZero.RemoveAllListeners();
        Destroy(go, 300f);
    }

    /// <summary>
    /// To use when the actor attached to this component is the one DEALING damage
    /// </summary>
    /// <param name="damageType">See "Hitbox" for list of damage types</param>
    /// <returns></returns>
    public Hitbox.Args GenerateHbArgs(Hitbox.Args baseArgs)
    {
        CalculateStats();
        float power = baseArgs.damageType == Hitbox.DamageType.Slash || baseArgs.damageType == Hitbox.DamageType.Blunt ? baseArgs.power + m_physAtk * m_physAtkScl : baseArgs.power + m_elemAtk * m_elemAtkScl;
        float knockback = baseArgs.knockback * baseArgs.power / 10;

        //power = damageType == Hitbox.DamageType.Slash || damageType == Hitbox.DamageType.Blunt ? m_physAtk : m_elemAtk;

        Hitbox.Args args = new Hitbox.ArgsBuilder()
            .WithTransform(transform)
            .WithPower(power)
            .WithKnockback(baseArgs.knockback)
            .WithDamageType(baseArgs.damageType)
            .Build();

        DeliverHitboxArgs.Invoke(args);
        return args;
    }
}

[CustomEditor(typeof(Status))]
public class Status_Inspector : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        Status status = (Status)target;

        if (GUILayout.Button("Calculate Stats"))
        {
            status.CalculateStats();
        }
    }
}