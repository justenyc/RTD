using System;
using UnityEngine;

[System.Serializable]
public class Item
{
    public string itemName;
    [TextArea(3, 10)]
    public string description;
    public Sprite uiThumbnail;
    public Hitbox.DamageType damageType;
    public float potency;
    public float density = 10;
    public float size = 1;
    public int consumptionRate = 1;
    public int maxStacks = 99;
    //TEMP: TODO: Refactor this into a dict instead
    public int onUseAnimID = 0;
    public GameObject onUsePrefab;
    public GameObject projectilePrefab;
    public GameObject onCollisionVfx;

    public Item_Effects.OnUseEffect onUseEffect;
    public Item_Effects.OnCollisionEffect[] onCollisionEffects;

    public Action<GameObject> OnUseSuccess;

    public void Use(GameObject go, Action<GameObject> onSuccessCallback = null)
    {
        OnUseSuccess += onSuccessCallback;
        Item_Effects.onUseEffects[onUseEffect].Invoke(go, this,
            (b) =>
            {
                if (b)
                {
                    OnUseSuccess?.Invoke(go);
                    return;
                }

                Logger.LogMessage($"<color=yellow>{go}</color> Failed to use <color=cyan>{itemName}</color>");
            });
    }

    public void Throw(RigidbodyThrower thrower, Vector3 direction, float throwStrength, int framesToDelayThrow = 0, Action onSuccessCallback = null)
    {
        var rb = projectilePrefab?.GetComponent<Rigidbody>();
        if (rb == null)
        {
            Logger.LogError($"A <color=cyan>Rigidbody</color> was not found on the Model Prefab: <color=yellow>{projectilePrefab.name}</color>");
            return;
        }

        var projectile = thrower.Prewarm(projectilePrefab);
        projectile.GetComponentInChildren<Item_Projectile>().InitProtocol(this, thrower.gameObject, thrower.transform.root.GetComponentsInChildren<Collider>());
        thrower.StartCoroutine(Helper.DelayActionByFixedTimeFrames(() => thrower.ThrowGameObject(projectile, direction.normalized * throwStrength + Vector3.up * throwStrength * 0.1f), framesToDelayThrow));

        onSuccessCallback?.Invoke();
    }
}
