using UnityEngine;

public class GravityManager : MonoBehaviour
{
    private Rigidbody2D rb;
    private bool isUpsideDown = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void FlipGravity()
    {
        isUpsideDown = !isUpsideDown;
        rb.gravityScale *= -1;

        transform.Rotate(180f, 0f, 0f);
    }

    public void FlipSpriteDirection()
    {
        //transform.localRotation = Quaternion.Euler(isUpsideDown ? 180f : 0f, 0f, 0f);
    }
 
}
