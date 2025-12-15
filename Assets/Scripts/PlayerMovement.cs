using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 4f;

    Rigidbody2D rb;
    Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        float moveX = Input.GetAxis("Horizontal");

        // حرکت فیزیکی درست
        rb.linearVelocity = new Vector2(moveX * moveSpeed, rb.linearVelocity.y);

        // انیمیشن
        animator.SetFloat("Speed", Mathf.Abs(moveX));

        // برگردوندن جهت
        if (moveX != 0)
        {
            transform.localScale = new Vector3(
                Mathf.Sign(moveX),
                1,
                1
            );
        }
    }
}
