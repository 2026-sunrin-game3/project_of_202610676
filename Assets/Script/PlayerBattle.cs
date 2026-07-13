using UnityEngine;

[System.Serializable]
public struct AttackRange
{
    public Vector2 offset, size;
    public bool drawGizmos;
}

public class PlayerBattle : MonoBehaviour
{  

    public EntityHealth health;
    public float atkCool;

    public EntityStat stat;
    PlayerMovement movement;

    public AttackRange DefaultAttack;
    [SerializeField] LayerMask EnemyLayer;
    void Start()
    {
        health = GetComponent<EntityHealth>();
        stat = GetComponent<EntityStat>();
        movement = GetComponent<PlayerMovement>();
    }

    public void Attack()
    {
        if (atkCool > 0)
        {
            return;
        }
        atkCool = 1;
        float dir = movement != null ? movement.direction : 1;
        Vector2 offset = new Vector2(DefaultAttack.offset.x * (dir >= 0 ? 1 : -1), DefaultAttack.offset.y);
        var col = Physics2D.OverlapBoxAll((Vector2)transform.position + offset, DefaultAttack.size, 0, EnemyLayer);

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

    void Update()
    {
        if (atkCool > 0)
        {
            float atkSpeed = stat != null ? stat.GetResultValue("atkSpeed") : 100;
            atkCool -= Time.deltaTime * atkSpeed / 100;
        }
    }

    void Draw(AttackRange range)
    {
        if (range.drawGizmos)
        {
            float dir = movement != null ? movement.direction : 1;
            Vector2 offset = new Vector2(range.offset.x * (dir >= 0 ? 1 : -1), range.offset.y);
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube((Vector2)transform.position + offset, range.size);
        }
    }

    void OnDrawGizmos()
    {
        Draw(DefaultAttack);
    }
}
