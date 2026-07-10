using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class EntityStat : MonoBehaviour
{
    
    public float attackDamage, defense, moveSpeed, atkSpeed;
    public float critPer, critDmg, attackPer;

    public enum MathType
    {
        Add,
        remove,
        Increase,
        Decrease
    }

    Dictionary<string, float> baseValue = new();
    Dictionary<string, float> resultValue = new();

    public List<Buff> buffs = new();
    public struct Buff
    {
        public string Key;
        public float Value;
        public MathType mathType;
    }

    [SerializeField]
    List<StatValue> defaultStats = new()
    {
        new StatValue(Key: "attackDamage", Value: 5),
        new StatValue(Key: "defense", Value: 1),
        new StatValue(Key: "moveSpeed", Value: 5),
        new StatValue(Key: "atkSpeed", Value: 1),
        new StatValue(Key: "critPer", Value: 5),
        new StatValue(Key: "critDmg", Value: 150),
        new StatValue(Key: "hurtDmg", Value: 0),
        new StatValue(Key: "increaseDamage", Value: 0)
    };
    struct StatValue
    {
        public string statName;
        public float value;

        public StatValue(string Key, float Value)
        {
            statName = Key;
            value = Value;
        }
    }
    
    void Start()
    {
        foreach (var stat in defaultStats)
        {
            baseValue[stat.statName] = stat.value;
            Calc(stat.statName);
        }
    }

    public float GetResultValue(string key)
    {
        return resultValue[key];
    }

    public float Calc(string key)
    {
        float value = baseValue[key];
        float increase = 1;

        foreach (Buff buf in buffs)
        {
            switch (buf.mathType)
            {
                case MathType.Add:
                    value += buf.Value;
                    break;
                case MathType.remove:
                    value -= buf.Value;
                    break;
                case MathType.Increase:
                    increase += buf.Value / 100f;
                    break;
                case MathType.Decrease:
                    increase -= buf.Value / 100f;
                    break;
            }
        }
        return resultValue[key] = value * increase;
    }
}
