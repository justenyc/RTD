using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Hitbox : MonoBehaviour
{
    public UnityEvent<Hurtbox> OnHitEvent;
    public List<Collider> collisionExceptions;
    
    [Tooltip("Hitbox.Args for quick testing")]
    [SerializeField] Args testArgs;

    Args args;

    [System.Serializable]
    public enum DamageType
    {
        Slash,
        Blunt,
        Fire,
        Light,
        Dark,
        Explosive,
        InstantDeath
    }

    [System.Serializable]
    public class Args
    {
        public Transform transform;
        public string name = "";
        public float power = 0;
        public float knockback = 0;
        //public Vector3 position = Vector3.zero;
        //public float size = 0;
        //public Vector3 rotation = Vector3.zero;
        public DamageType damageType = DamageType.Blunt;
        public List<GameObject> exceptions;
    }

    public class ArgsBuilder
    {
        Args args = new Args();

        public ArgsBuilder WithTransform(Transform _transform)
        {
            args.transform = _transform;
            return this;
        }

        public ArgsBuilder WithName(string _name)
        {
            args.name = _name;
            return this;
        }

        public ArgsBuilder WithPower(float _power)
        {
            args.power = _power;
            return this;
        }

        public ArgsBuilder WithKnockback(float _knockback)
        {
            args.knockback = _knockback;
            return this;
        }

        //public ArgsBuilder WithPosition(Vector3 _position)
        //{
        //    args.position = _position;
        //    return this;
        //}

        //public ArgsBuilder WithSize(float _size)
        //{
        //    args.size = _size;
        //    return this;
        //}

        //public ArgsBuilder WithRotation(Vector3 _rotation)
        //{
        //    args.rotation = _rotation;
        //    return this;
        //}

        public ArgsBuilder WithDamageType(DamageType _damageType)
        {
            args.damageType = _damageType;
            return this;
        }

        public ArgsBuilder WithExceptions(List<GameObject> _exceptions)
        {
            args.exceptions = _exceptions;
            return this;
        }

        public Args Build()
        {
            return args;
        }
    }

    private void OnTriggerEnter(Collider other)
    { 
        Logger.LogMessage($"{other.name} : {other.gameObject.layer}");
        for (int i = 0; i < collisionExceptions.Count; i++)
        {
            Logger.LogMessage($"{other.gameObject} : {collisionExceptions[i].gameObject} | {other.gameObject == collisionExceptions[i].gameObject}");
            if (other.gameObject == collisionExceptions[i].gameObject)
            {
                return;
            }
        }

        Hurtbox hurtbox = other.GetComponentInAll<Hurtbox>();
        if (hurtbox != null)
        {
            Logger.LogMessage($"{this.name} : {other.name}");
            if (OnHitEvent != null)
            {
                OnHitEvent.Invoke(hurtbox);
            }
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.TryGetComponent(out Hurtbox hurtbox))
        {
            Logger.LogMessage($"{this.name} : {other.gameObject.name}");
            if (OnHitEvent != null)
            {
                OnHitEvent.Invoke(hurtbox);
            }
        }
    }

    public void Testing_Hitbox(Hurtbox hb)
    {
        Args a = new ArgsBuilder()
            .WithName("TEST")
            .WithTransform(transform)
            .WithPower(11)
            .WithDamageType(DamageType.Blunt)
            .Build();

        hb.PostOnHurt(testArgs);
    }

    public void ProcessHurtbox(Action<Hurtbox> process, Hurtbox hurtbox)
    {
        process?.Invoke(hurtbox);
    }

    public void SetArgs(Args _args)
    {
        args = _args;
    }
}
