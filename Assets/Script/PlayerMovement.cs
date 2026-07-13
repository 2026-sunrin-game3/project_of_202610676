using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rigid;
    EntityStat stat;
    public float JumpPower = 10f;
    public float direction = 1f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundDist = 0.1f;

    void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
        stat = GetComponent<EntityStat>();
    }

    public void Move(Vector2 axis)
    {
        if (axis.x != 0)
        {
            direction = axis.x > 0 ? 1 : -1;
        }

        float moveSpeed = stat != null ? stat.GetResultValue("moveSpeed") : 3f;
        transform.Translate(axis.normalized * moveSpeed * Time.deltaTime);
    }

    public void SetVelocity(Vector2 dir)
        {
        rigid.linearVelocity = dir;
    }

    public bool OnGround()
    {
        Vector2 center = transform.position + Vector3.down * groundDist * 0.5f;
        Vector2 size = new Vector3(0.1f, groundDist);
        Collider2D[] cast = Physics2D.OverlapBoxAll(center, size, 0f, groundLayer);

        return cast.Length > 0;
    }

    public void Jump()
    {
        if (OnGround())
        {
            SetVelocity(Vector2.up * JumpPower);
        }
    }

    public void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawCube(transform.position + Vector3.down * groundDist * 0.5f, new Vector3(0.1f, groundDist, 0));
    }
}
