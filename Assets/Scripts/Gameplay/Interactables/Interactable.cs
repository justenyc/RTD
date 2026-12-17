using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour
{
    [SerializeField] GameObject highlightObject;
    [SerializeField] UnityEvent<Player.PlayerController> OnPlayerInteractEvent;
    [SerializeField] protected InteractionHub hub;

    [SerializeField] protected bool isInteracting;
    [SerializeField] protected bool destroyAfterInteract;

    public GameObject HighlightObject => highlightObject;

    public virtual void Interact(Player.PlayerController player)
    {
        Logger.LogMessage($"Interact on {gameObject.name} called");
        OnPlayerInteractEvent?.Invoke(player);
    }

    public void SetHub(InteractionHub newHub)
    {
        hub = newHub;
    }
}