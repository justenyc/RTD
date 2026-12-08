using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Rotate Towards", story: "Set [RotateTowards] Target to [StalkTarget]", category: "Action", id: "f1c2828195654201edcb4be3882692b6")]
public partial class BHVA_EnableComponentAction : Action
{
    [SerializeReference] public BlackboardVariable<RotateTowards> RotateTowards;
    [SerializeReference] public BlackboardVariable<Transform> StalkTarget;

    protected override Status OnStart()
    {
        RotateTowards.Value.targetTransform = StalkTarget;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

