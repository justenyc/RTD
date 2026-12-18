using UnityEngine;

public class RotateTowards : MonoBehaviour
{
    public Transform targetTransform;
    public Vector3 target;

    void LateUpdate()
    {
        if (targetTransform != null)
        {
            target = new Vector3(targetTransform.position.x, this.transform.position.y, targetTransform.position.z);
            transform.LookAt(target);
            return;
        }

        transform.LookAt(target);
    }

    public void OverrideTargetTransform(Vector3 position)
    {
        targetTransform = null;
        target = new Vector3(position.x, this.transform.position.y, position.z);
    }
}
