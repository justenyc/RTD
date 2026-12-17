using DG.Tweening;
using Player;
using Unity.AppUI.UI;
using UnityEngine;

public class Move : Interactable
{
    [SerializeField] float moveTime = 1;
    [SerializeField] Vector3[] positions;

    [Header("Debug")]
    [SerializeField] int currentPosition = 0;

    DG.Tweening.Sequence moveSequence;

    public override void Interact(PlayerController player)
    {
        Execute(player);
    }

    void Execute(PlayerController player)
    {
        if (currentPosition >= positions.Length - 1)
        {
            currentPosition = 0;
        }
        else
        {
            currentPosition += 1;
        }

        moveSequence = DOTween.Sequence();

        if (moveSequence.IsPlaying())
        {
            moveSequence.Kill();
        }
        
        transform.DOLocalMove(positions[currentPosition], moveTime);

        moveSequence.OnComplete(() => moveSequence.Kill());
    }
}