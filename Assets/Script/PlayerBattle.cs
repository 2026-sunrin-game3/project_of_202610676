using UnityEngine;

public class PlayerBattle : MonoBehaviour
{  

    public EntityHealth health;

    public EntityStat stat;

    [System.Serializable]
    public struct AttackRange
    {
        public Vector2 offset, size;
        public bool drawGizmos;
    }
    
    public AttackRange DefaultAttack;
    [SerializeField] LayerMask EnemyLayer;
    void Start()
    {
        health = GetComponent<EntityHealth>();
        stat = GetComponent<EntityStat>();
    }

    public void Attack()
    {
        var col = Physics2D.OverlapBoxAll((Vector2)transform.position + DefaultAttack.offset, DefaultAttack.size, 0, EnemyLayer);
    
        foreach (var target in col)
        {
            EntityHealth hp = target.GetComponent<EntityHealth>();
            if (hp != null)
            {
                hp.GetDamage(stat.GetResultValue("attackDamage"), health);
            }
        }
    }
    
    void Draw(AttackRange range)
    {
        if (range.drawGizmos)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube((Vector2)transform.position + range.offset, range.size);
        }
    }

    void OnDrawGizmos()
    {
        Draw(DefaultAttack);
    }
}
