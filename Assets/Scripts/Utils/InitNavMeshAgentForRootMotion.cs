using UnityEngine;
using UnityEngine.AI;

public class InitNavMeshAgentForRootMotion : MonoBehaviour
{
    [SerializeField] private CharacterController controller;
    [SerializeField] private Animator animator;
    [SerializeField] private NavMeshAgent agent;
    

    void OnAnimatorMove()
    {
        Vector3 delta = animator.deltaPosition;
        delta.y += Physics.gravity.y * Time.deltaTime; // Apply gravity

        // Physically collides with all colliders in the scene
        controller.Move(delta);

        // Keep the NavMeshAgent synced to your actual physical position
        // agent.nextPosition = transform.position;
    }
}
