using UnityEngine;

[CreateAssetMenu(fileName = "InfantryName AreaDamageM", menuName = "Game Data/Modules/Effect Modules/AreaDamageM")]
public class AreaDamageM : ScriptableObject
{
    [SerializeField, Min(0)] private float damageRange;

    public float DamageRange => damageRange;


    public IInfantryEffectBehaviour CreateBehaviour(Infantry owner)
        => new AreaDamageMB(owner, this);



    private class AreaDamageMB : IInfantryEffectBehaviour
    {
        private readonly Infantry owner;
        private readonly AreaDamageM cfg;

        public AreaDamageMB(Infantry owner, AreaDamageM cfg)
        {
            this.owner = owner;
            this.cfg = cfg;
        }

        public void ApplyEffect() => throw new System.NotImplementedException();
        public void OnInit() => throw new System.NotImplementedException();
        public void OnReset() => throw new System.NotImplementedException();
        public void OnStart() => throw new System.NotImplementedException();
        public void TickFixedUpdate() => throw new System.NotImplementedException();
        public void TickUpdate() => throw new System.NotImplementedException();
    }
}