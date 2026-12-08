using UnityEngine;
using UnityEngine.Events;

public class LateUpdateUtil : MonoBehaviour
{
    public UnityEvent PostLateUpdate;

    private void LateUpdate()
    {
        PostLateUpdate?.Invoke();
    }
}