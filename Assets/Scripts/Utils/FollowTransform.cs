using UnityEngine;

public class FollowTransform : MonoBehaviour
{
    [SerializeField] Transform transformToFollow;

    private void Start()
    {
        transform.parent = null;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = transformToFollow.position;
    }
}
