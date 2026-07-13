using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class EntityStat : MonoBehaviour
{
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
        new StatValue(Key: "atkSpeed", Value: 100),
        new StatValue(Key: "moveSpeed", Value: 5),
        new StatValue(Key: "critPer", Value: 5),
        new StatValue(Key: "critDmg", Value: 150),
        new StatValue(Key: "hurtDmg", Value: 0),
        new StatValue(Key: "increaseDamage", Value: 0)
    };

    [System.Serializable]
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
        if (resultValue.TryGetValue(key, out float value))
        {
            return value;
        }

        if (baseValue.ContainsKey(key))
        {
            return Calc(key);
        }

        Debug.LogWarning($"EntityStat: '{key}' 스탯이 {name}의 Default Stats에 없어 0으로 처리합니다.");
        return 0f;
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
