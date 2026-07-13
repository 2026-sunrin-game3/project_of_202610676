using System;
using UnityEngine;
using System.Collections.Generic;

public class EntityHealth : MonoBehaviour
{
    public float health, maxHealth;
    public bool isDeath;
    public EntityStat stat;


    public struct Context
    {
        public float damage;
        public EntityHealth attacker;
        public bool canceled;

    }

    List<Action<Context>> onGetDamage = new();
    List<Action<Context>> onGiveDamage = new();
    List<Action<Context>> onDeath = new();

    public void resetHealth()
    {
        health = maxHealth;
    }
    public void OnGetDamage(Action<Context> action)
    {
        onGetDamage.Add(action);
    }
    public void OnGiveDamage(Action<Context> action)
    {
        onGiveDamage.Add(action);
    }
    public void OnDeath(Action<Context> action)
    {
        onDeath.Add(action);
    }

    void Start()
    {
        stat = GetComponent<EntityStat>();
        resetHealth();
    }

    public void GetDamage(float damage, EntityHealth attacker = null)
    {
        if (isDeath)
        {
            return;
        }

        Context ctx = new Context();
        ctx.damage = damage;
        ctx.attacker = attacker;

        float critPer = 0, critMul = 0, inc = 0;

        foreach (var c in onGetDamage)
        {
            c.Invoke(ctx);


        }

        if (attacker != null)
        {
            if (attacker.stat != null)
            {
                critPer = attacker.stat.GetResultValue("critPer");
                critMul = attacker.stat.GetResultValue("critDmg");
                inc = attacker.stat.GetResultValue("increaseDamage");
            }
            foreach (var c in attacker.onGiveDamage)
            {
                c.Invoke(ctx);
            }
        }

        if (ctx.canceled)
        {
            return;
        }

        float hurtDmg = stat != null ? stat.GetResultValue("hurtDmg") : 0;
        float defense = stat != null ? stat.GetResultValue("defense") : 0;

        float dmg = ctx.damage * (1 - hurtDmg / 100) * (1 + inc / 100);

        bool isCrit = UnityEngine.Random.value < critPer / 100;
        if (isCrit)
        {
            dmg *= critMul / 100;
        }

        dmg *= 100 / (100 + defense);
        dmg = Mathf.Max(1, Mathf.Ceil(dmg));

        DamageIndicator.Spawn(transform.position, dmg, isCrit);

        health -= dmg;

        if (health <= 0)
        {
            isDeath = true;
            health = 0;

            foreach (var c in onDeath)
            {
                c.Invoke(ctx);
            }
        }
    }
}
