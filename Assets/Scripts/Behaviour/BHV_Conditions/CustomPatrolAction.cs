using System;
using System.Collections.Generic;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Patrol Action (Root Motion)", story: "[Agent] navigates through [Waypoints] in order", category: "Action", id: "f0b9ea57d8c95dc3806807f861dab159")]
public partial class CustomPatrolAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<RotateTowards> RotateTowardsComp;
    [SerializeReference] public BlackboardVariable<List<GameObject>> Waypoints;
    [SerializeReference] public BlackboardVariable<Vector2> WaitTimeRange;
    [SerializeReference] public BlackboardVariable<float> DistanceThreshold = new(0.2f);
    [SerializeReference] public BlackboardVariable<Transform> StalkTarget;

    private NavMeshAgent m_NavMeshAgent;
    private RotateTowards m_rotateTowardsComp;
    [CreateProperty] private int m_CurrentPatrolPoint = 0;
    [SerializeReference] public BlackboardVariable<bool> PreserveLatestPatrolPoint = new(false);
    [CreateProperty] private float m_WaypointWaitTimer;
    [CreateProperty] private bool m_Waiting;
    [CreateProperty] private float m_OriginalStoppingDistance = -1f;
    [CreateProperty] private Transform m_CurrentTarget;
    [CreateProperty] private Vector2 m_waitTimeRange;



    protected override Status OnStart()
    {
        if (Agent.Value == null)
        {
            LogFailure("No agent assigned.");
            return Status.Failure;
        }

        if (Waypoints.Value == null || Waypoints.Value.Count == 0)
        {
            LogFailure("No waypoints to patrol assigned.");
            return Status.Failure;
        }

        if(RotateTowardsComp.Value == null)
        {
            LogFailure("No RotateTowards assigned");
            return Status.Failure;
        }

        Initialize();

        m_Waiting = false;
        m_WaypointWaitTimer = 0.0f;

        MoveToNextWaypoint();
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (Agent.Value == null || Waypoints.Value == null)
        {
            return Status.Failure;
        }

        if (StalkTarget.Value != null)
        {
            return Status.Success;
        }

        if (m_Waiting)
        {
            if (m_WaypointWaitTimer > 0.0f)
            {
                m_WaypointWaitTimer -= Time.deltaTime;
            }
            else
            {
                m_WaypointWaitTimer = 0f;
                m_Waiting = false;
                MoveToNextWaypoint();
            }
        }
        else
        {
            float distance = GetDistanceToWaypoint();
            bool destinationReached = distance <= DistanceThreshold;
            m_rotateTowardsComp.OverrideTargetTransform(m_NavMeshAgent.steeringTarget);

            // Check if we've reached the waypoint (ensuring NavMeshAgent has completed path calculation if available)
            if (destinationReached && (m_NavMeshAgent == null || !m_NavMeshAgent.pathPending))
            {
                m_WaypointWaitTimer = UnityEngine.Random.Range(m_waitTimeRange.x, m_waitTimeRange.y);//WaypointWaitTime.Value;
                m_Waiting = true;

                return Status.Running;
            }
            else if (m_NavMeshAgent == null) // transform-based movement
            {
                //m_CurrentSpeed = NavigationUtility.SimpleMoveTowardsLocation(Agent.Value.transform, m_CurrentTarget, Speed, distance, 1f);
            }
        }
        return Status.Running;
    }

    protected override void OnEnd()
    {
        if (m_NavMeshAgent != null)
        {
            if (m_NavMeshAgent.isOnNavMesh)
            {
                m_NavMeshAgent.ResetPath();
            }
            m_NavMeshAgent.stoppingDistance = m_OriginalStoppingDistance;
        }
    }

    void Initialize()
    {
        m_NavMeshAgent = Agent.Value.GetComponent<NavMeshAgent>();
        m_rotateTowardsComp = RotateTowardsComp.Value;
        if (m_NavMeshAgent != null)
        {
            if (m_NavMeshAgent.isOnNavMesh)
            {
                m_NavMeshAgent.ResetPath();
            }

            m_OriginalStoppingDistance = m_NavMeshAgent.stoppingDistance;
            m_NavMeshAgent.stoppingDistance = DistanceThreshold;
        }

        m_CurrentPatrolPoint = PreserveLatestPatrolPoint.Value ? m_CurrentPatrolPoint - 1 : -1;
        m_waitTimeRange = WaitTimeRange.Value;
    }

    private float GetDistanceToWaypoint()
    {
        if (m_NavMeshAgent != null)
        {
            return m_NavMeshAgent.remainingDistance;
        }

        Vector3 targetPosition = m_CurrentTarget.position;
        Vector3 agentPosition = Agent.Value.transform.position;
        agentPosition.y = targetPosition.y; // Ignore y for distance check.
        return Vector3.Distance(agentPosition, targetPosition);
    }

    private void MoveToNextWaypoint()
    {
        m_CurrentPatrolPoint = (m_CurrentPatrolPoint + 1) % Waypoints.Value.Count;

        m_CurrentTarget = Waypoints.Value[m_CurrentPatrolPoint].transform;
        if (m_NavMeshAgent != null && m_rotateTowardsComp != null)
        {
            m_NavMeshAgent.SetDestination(m_CurrentTarget.position);
        }
    }
}

