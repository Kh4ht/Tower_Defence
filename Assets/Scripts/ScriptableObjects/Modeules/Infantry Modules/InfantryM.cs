using UnityEngine;

public abstract class InfantryM : ScriptableObject //, IModule<Infantry>
{
    public abstract IInfantryBehaviour CreateBehaviour(Infantry owner);
}




public abstract class InfantryAttackM : InfantryM
{
    [Header("Common stats")]

    [SerializeField, Min(0.1f)]
    private float cooldown = 1f;
    
    [SerializeField, Min(0)]
    private float damageMultiplier = 1f;

    [SerializeField, Min(0)]
    private float attackRange = 0.3f;

    [SerializeField, Min(0), Tooltip("Needed Only For Friendly Infantries")]
    private float searchRange = 0.3f;

    public float Cooldown => cooldown;
    public float DamageMultiplier => damageMultiplier;
    public float AttackRange => attackRange;
    public float SearchRange => searchRange;
}