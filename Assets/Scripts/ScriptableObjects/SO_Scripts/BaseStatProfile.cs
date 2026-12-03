using UnityEngine;
using RotaryHeart.Lib.SerializableDictionary;
using System.Runtime.InteropServices.WindowsRuntime;

[CreateAssetMenu(fileName = "StatProfile", menuName = "Scriptable Objects/StatProfile")]
public class BaseStatProfile : ScriptableObject
{
    [Tooltip("The base amount of HP the character has at level 1")]
    [SerializeField] float baseHp = 100;

    [Tooltip("Base damage reduction for physical damage")]
    [SerializeField] float physDef = 1;

    [Tooltip("Base damage reduction for other damage")]
    [SerializeField] float elemDef = 1;

    [Tooltip("Base attack rating for physical damage")]
    [SerializeField] float physAtk = 1;

    [Tooltip("Base attack rating for other damage")]
    [SerializeField] float elemAtk = 1;

    [Tooltip("Affects HP scaling per level")]
    [SerializeField] float constitution = 1;

    [Tooltip("Affects physical damage reduction scaling per level")]
    [SerializeField] float toughness = 1;

    [Tooltip("Affects other damage reduction scaling per level")]
    [SerializeField] float spirit = 1;

    [Tooltip("Affects physical damage scaling per level")]
    [SerializeField] float strength = 1;

    [Tooltip("Affect other damage scaling per level")]
    [SerializeField] float mysticism = 1;

    [Tooltip("Specified damage type resistances")]
    [SerializeField] SerializableDictionaryBase<Hitbox.DamageType, float> resistances = new();

    [Tooltip("The base amount of stance the character has at level 1")]
    [SerializeField] float baseStance = 100;

    [Tooltip("How long it takes in seconds for stance to start recovering after taking stance damage")]
    [SerializeField] float stanceRecovCd = 1f;

    [Tooltip("How quickly stance recovers after waiting for stanceRecovCd. Set to negative number for instant")]
    [SerializeField] float stanceRecovSpeed = 1f;

    [Tooltip("The stance threshold to trigger a light hitstun reaction")]
    [SerializeField] float stanceThresholdLight = 75;

    [Tooltip("The stance threshold to trigger a medium hitstun reaction")]
    [SerializeField] float stanceThresholdMedium = 50;

    [Tooltip("The stance threshold to trigger a heavy hitstun reaction")]
    [SerializeField] float stanceThresholdHeavy = 25;

    [Tooltip("The stance threshold to trigger a knockdown")]
    [SerializeField] float stanceThresholdKnockdown = 0;
    
    public float BaseHp => baseHp;
    public float PhysDef => physDef;
    public float ElemDef => elemDef;
    public float PhysAtk => physAtk;
    public float ElemAtk => elemAtk;
    public float Constitution => constitution;
    public float Toughness => toughness;
    public float Spirit => spirit;
    public float Strength => strength;
    public float Mysticism => mysticism;
    public SerializableDictionaryBase<Hitbox.DamageType, float> Resistances => resistances;
    public float BaseStance => baseStance;
    public float StanceRecoverCd => stanceRecovCd;
    public float StanceRecovSpeed => stanceRecovSpeed;
    public float StanceThresholdLight => stanceThresholdLight;
    public float StanceThresholdMedium => stanceThresholdMedium;
    public float StanceThresholdHeavy => stanceThresholdHeavy;
    public float StanceThresholdKnockdown => stanceThresholdKnockdown;
}
