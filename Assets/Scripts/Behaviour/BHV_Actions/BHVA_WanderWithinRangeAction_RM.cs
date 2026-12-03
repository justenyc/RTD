using System;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "BHVA_WanderWithinRangeAction_RM", story: "[Agent] wanders randomly within [Bounds]", category: "Action", id: "befdad96debafe6671cc8b1f82c2ce92")]
public partial class BHVA_WanderWithinRangeAction_RM : Action
{
    [SerializeReference] public BlackboardVariable<NavMeshAgent> Agent;
    [SerializeReference] public BlackboardVariable<RotateTowards> RotateTowardsComp;
    [SerializeReference] public BlackboardVariable<BoxCollider> Bounds;
    [SerializeReference] public BlackboardVariable<float> DistanceThreshold = new BlackboardVariable<float>(0.2f);
    [SerializeReference] public BlackboardVariable<Transform> StalkTarget;
    

    private NavMeshAgent m_NavMeshAgent;
    private RotateTowards m_rotateTowardsComp;
    [CreateProperty] private float m_OriginalStoppingDistance = -1f;
    private Vector3 randomPositionWithinBounds;



    protected override Status OnStart()
    {
        if (Agent.Value == null || Bounds.Value == null)
        {
            return Status.Failure;
        }

        randomPositionWithinBounds = new Vector3(
            UnityEngine.Random.Range(Bounds.Value.bounds.min.x, Bounds.Value.bounds.max.x),
            UnityEngine.Random.Range(Bounds.Value.bounds.min.y, Bounds.Value.bounds.max.y),
            UnityEngine.Random.Range(Bounds.Value.bounds.min.z, Bounds.Value.bounds.max.z)
            );

        NavMeshHit hit;
        for (int ii = 0; ii < 10; ii++)
        {
            if (NavMesh.SamplePosition(randomPositionWithinBounds, out hit, Bounds.Value.bounds.extents.magnitude, NavMesh.AllAreas))
            {
                randomPositionWithinBounds = hit.position;
                bool result = Agent.Value.SetDestination(randomPositionWithinBounds);
                
                return Initialize();
            }
        }

        return Status.Failure;
    }

    protected override Status OnUpdate()
    {
        if (Agent.Value == null || RotateTowardsComp == null)
        {
            return Status.Failure;
        }

        if (StalkTarget.Value != null)
        {
            return Status.Success;
        }

        Vector3 agentPosition, locationPosition;
        float distance = GetDistanceToLocation(out agentPosition, out locationPosition);
        m_rotateTowardsComp.OverrideTargetTransform(m_NavMeshAgent.steeringTarget);
        bool destinationReached = distance <= DistanceThreshold;

        if (destinationReached && (m_NavMeshAgent == null || !m_NavMeshAgent.pathPending))
        {
            return Status.Success;
        }
        //else if (m_NavMeshAgent == null) // transform-based movement
        //{
        //    m_CurrentSpeed = NavigationUtility.SimpleMoveTowardsLocation(Agent.Value.transform, locationPosition, Speed, distance, SlowDownDistance);
        //}

        return Status.Running;
    }

    protected override void OnEnd()
    {
        //UpdateAnimatorSpeed(0f);

        if (m_NavMeshAgent != null)
        {
            if (m_NavMeshAgent.isOnNavMesh)
            {
                m_NavMeshAgent.ResetPath();
            }
            m_NavMeshAgent.stoppingDistance = m_OriginalStoppingDistance;
        }
    }

    private Status Initialize()
    {
        if (GetDistanceToLocation(out Vector3 agentPosition, out Vector3 locationPosition) <= DistanceThreshold)
        {
            return Status.Success;
        }

        // If using a navigation mesh, set target position for navigation mesh agent.
        m_NavMeshAgent = Agent.Value.GetComponentInChildren<NavMeshAgent>();
        m_rotateTowardsComp = RotateTowardsComp.Value;

        if (m_NavMeshAgent != null && m_rotateTowardsComp != null)
        {
            m_OriginalStoppingDistance = m_NavMeshAgent.stoppingDistance;
            m_NavMeshAgent.stoppingDistance = DistanceThreshold;

            return Status.Running;
        }

        //m_Animator = Agent.Value.GetComponentInChildren<Animator>();
        return Status.Failure;
    }

    private float GetDistanceToLocation(out Vector3 agentPosition, out Vector3 locationPosition)
    {
        agentPosition = Agent.Value.transform.position;
        locationPosition = randomPositionWithinBounds;
        return Vector3.Distance(new Vector3(agentPosition.x, locationPosition.y, agentPosition.z), locationPosition);
    }
}

