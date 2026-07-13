using System.Collections;
using UnityEngine;

public abstract class Enemy : MonoBehaviour
{
    private Rigidbody2D rigid;
    public EntityHealth health;
    public EntityStat stat;
    public float direction;
    [SerializeField] AttackRange DefaultAttack;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundDist = 0.1f;
    public float atkCool;
    [SerializeField] LayerMask TargetLayer;
    [SerializeField] float deathDelay = 1f;
    void Start()
    {
        rigid = GetComponent<Rigidbody2D>();
        health = GetComponent<EntityHealth>();
        stat = GetComponent<EntityStat>();

        if (health != null)
        {
            health.OnDeath(OnDeath);
        }
    }

    void OnDeath(EntityHealth.Context ctx)
    {
        StopAllCoroutines();
        if (rigid != null)
        {
            rigid.linearVelocity = Vector2.zero;
        }
        StartCoroutine(DestroyAfterDelay());
    }

    IEnumerator DestroyAfterDelay()
    {
        yield return new WaitForSeconds(deathDelay);
        Destroy(gameObject);
    }

    public void Move(Vector2 axis)
    {
        float moveSpeed = stat != null ? stat.GetResultValue("moveSpeed") : 3f;
        transform.Translate(axis.normalized * moveSpeed * Time.deltaTime);
    }

    public void SetVelocity(Vector2 dir)
    {
        rigid.linearVelocity = dir;
    }

    public void Chase(Transform target)
    {
        if (target.position.x > transform.position.x)
        {
            Move(Vector2.right);
        }
        else
        {
            Move(Vector2.left);
        }
    }

    public bool OnGround()
    {
        Vector2 center = transform.position + Vector3.down * groundDist * 0.5f;
        Vector2 size = new Vector3(0.1f, groundDist);
        Collider2D[] cast = Physics2D.OverlapBoxAll(center, size, 0f, groundLayer);

        return cast.Length > 0;
    }
    public void Attack()
    {
        if (atkCool > 0)
        {
            return;
        }
        atkCool = 1;
        Vector2 offset = new Vector2(DefaultAttack.offset.x * (direction >= 0 ? 1 : -1), DefaultAttack.offset.y);
        var col = Physics2D.OverlapBoxAll((Vector2)transform.position + offset, DefaultAttack.size, 0, TargetLayer);

        foreach (var target in col)
        {
            EntityHealth hp = target.GetComponent<EntityHealth>();
            if (hp != null)
            {
                float attackDamage = stat != null ? stat.GetResultValue("attackDamage") : 1;
                hp.GetDamage(attackDamage, health);
            }
        }
    }
    
    void Draw(AttackRange range)
    {
        if (range.drawGizmos)
        {
            Vector2 offset = new Vector2(range.offset.x * (direction >= 0 ? 1 : -1), range.offset.y);
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube((Vector2)transform.position + offset, range.size);
        }
    }

    public void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawCube(transform.position + Vector3.down * groundDist * 0.5f, new Vector3(0.1f, groundDist, 0));
        Draw(DefaultAttack);
    }

    void Update()
    {
        
    }
    
}
