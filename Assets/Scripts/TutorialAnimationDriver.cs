using UnityEngine;

public class TutorialAnimationDriver : MonoBehaviour
{
    [SerializeField] private Animator animator;

    [SerializeField] private bool isCarrying;
    [SerializeField] private GameObject vase;

    [SerializeField] private bool isSlipping;

    private void Update()
    {
        UpdateCarry();
        UpdateSlipping();
    }

    private void UpdateCarry()
    {
        animator.SetBool("bIsCarrying", isCarrying);
        vase.SetActive(isCarrying);
    }

    private void UpdateSlipping()
    {
        animator.SetBool("bIsSlipping", isSlipping);
        animator.SetFloat("Speed", 5.0f);
    }
}
