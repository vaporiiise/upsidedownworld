using UnityEngine;

public class GravityBox : MonoBehaviour, IDamageable
{
    private Rigidbody2D rb;
    private bool isUpsideDown = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Damage(float damage)
    {
        FlipGravity();
    }

    private void FlipGravity()
    {
        isUpsideDown = !isUpsideDown;
        rb.gravityScale *= -1;

        transform.Rotate(180f, 0f, 0f);
    }
}