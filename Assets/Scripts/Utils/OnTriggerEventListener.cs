using UnityEngine;
using UnityEngine.Events;

public class OnTriggerEventListener : MonoBehaviour
{
    [SerializeField] UnityEvent triggerEnter;
    [SerializeField] UnityEvent triggerStay;
    [SerializeField] UnityEvent triggerExit;

    private void OnTriggerEnter(Collider other)
    {
        triggerEnter?.Invoke();
    }
}
