using KH;
using NaughtyAttributes;
using UnityEngine;

public abstract class EnemyInfData : InfantryData
{
    [HorizontalLine(color: EColor.Blue), Header("Enemy Infantry specific stats")]

    [SerializeField, Min(1)]
    private int maxHealth = 10;

    [SerializeField, Min(0), Tooltip("Coins Dropped On Death")]
    private int killCoinPrize = 3;

    [SerializeField, Range(0, 20), Tooltip("When Entering the Village, How Many Villagers can It Kill Before Leaving")]
    private int villagerKills = 1;

    [SerializeField, Min(0f)]
    private float baseDamage = 2f;

    [SerializeField, Tooltip("Whether This Enemy Can Be Stopped By Friendly Infantries")] 
    private bool isBlockable = true;

    [SerializeField, Tooltip("Whether This Enemy Can Be Targeted/Seen By Friendly Infantries Or Towers")]
    private bool defaultIsInvisible = false;



    public int MaxHealth => maxHealth;
    public int KillCoinPrize => killCoinPrize;
    public int VillagerKills => villagerKills;
    public float BaseDamage => baseDamage;
    public bool IsBlockable => isBlockable;
    public bool DefaultIsInvisible => defaultIsInvisible;

    // Add enemy-specific fields (boss flags, path modifiers, etc.)
}
