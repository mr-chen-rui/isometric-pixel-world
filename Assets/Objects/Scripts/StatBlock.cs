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
}
