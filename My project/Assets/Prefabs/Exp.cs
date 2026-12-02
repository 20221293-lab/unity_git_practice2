using UnityEngine;

public class Exp : MonoBehaviour
{
    private Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();

    }

    // Update is called once per frame
    void Update()
    {
        if (animator == null) ;

        AnimatorStateInfo state =
            animator.GetCurrentAnimatorStateInfo(0);

        if(state.normalizedTime >= 1f&&
            !animator.IsInTransition(0))
        {
            Destroy(gameObject);
        }
    }
}
