using System;
using UnityEngine;

public class StatBlock : MonoBehaviour
{
    [Header("Ability Scores")]
    public int STR = 10;
    public int CON = 10;
    public int DEX = 10;
    public int INT = 10;
    public int WIS = 10;
    [Header("Stats")]
    public float maxHealth;
    public float maxShield;
    public float healthRegen;
    public float shieldRegen;
    public float speed = 5f;

    float health = 1;
    float shield = 1;

    void OnEnable()
    {
        health = maxHealth;
        shield = maxShield;
    }

    public void regenStats()
    {
        if (health > 0)
        {
            health += healthRegen * Time.deltaTime;
            if (health > maxHealth)
            {
                health = maxHealth;
                shield += shieldRegen * Time.deltaTime;
                if (shield > maxShield)
                {
                    shield = maxShield;
                }
            }
        }
    }
    public enum RollModifier
    {
        NORMAL,
        ADVANTAGE,
        DISADVANTAGE
    }

    // Make an ability check with the given ability score (e.g. STR, CON, WIS, etc.). 
    // If a d20 roll plus modifiers is greater than the difficulty, returns true. Otherwise, returns false
    public bool makeCheck(int score, int difficulty, RollModifier rollModifier = RollModifier.NORMAL, int additionalBonus = 0)
    {
        int roll = 0;
        if (rollModifier == RollModifier.NORMAL)
        {
            roll = UnityEngine.Random.Range(1,20);
        }
        else if (rollModifier == RollModifier.ADVANTAGE)
        {
            roll = Math.Max(UnityEngine.Random.Range(1,20), UnityEngine.Random.Range(1,20));
        }
        else if (rollModifier == RollModifier.DISADVANTAGE)
        {
            roll = Math.Min(UnityEngine.Random.Range(1,20), UnityEngine.Random.Range(1,20));
        }
        roll += additionalBonus;
        roll += (int)Math.Floor((score - 10)/2f);

        return (roll >= difficulty);
        
    }
}
