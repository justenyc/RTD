using Player;
using UnityEngine;

public class SwordVfxHelper : MonoBehaviour
{
    [SerializeField] PlayerController playerController;
    [SerializeField] GameObject swordObject;
    [SerializeField] GameObject particleObject;
    [SerializeField] ParticleSystem particleObjectSystem;

    public void SwordAppear()
    {
        if (swordObject.activeSelf) return;

        swordObject.SetActive(true);
        particleObject.SetActive(true);
        particleObjectSystem.Stop();
        particleObjectSystem.Play();
        playerController.Animator.SetBool("HasSword", true);
    }

    public void SwordDisappear()
    {
        if (!swordObject.activeSelf) return;

        swordObject.SetActive(false);
        particleObject.SetActive(true);
        particleObjectSystem.Stop();
        particleObjectSystem.Play();
        playerController.Animator.SetBool("HasSword", false);
    }
}
