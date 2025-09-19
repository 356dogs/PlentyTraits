using BNAPI;
using Voxels.TowerDefense;

namespace PlentyTraits
{
    public class Thorns : HeroUpgradeDefinition, IAttackResponder
    {
        public static readonly string THORNS_ID = "Hero_Trait_Thorns";

        public Thorns()
        {
            Plugin.logger.LogInfo("THORNS CREATED");
            upgradeType = CreateInstance<HeroUpgradeType>();
            upgradeType.typeEnum = HeroUpgradeTypeEnum.Trait;
            upgradeType.canBeStartItem = true;
            upgradeType.unknownNameTerm = "META_INVENTORY/UNKNOWN/TRAIT/NAME";
            upgradeType.unknownDescriptionTerm = "META_INVENTORY/UNKNOWN/TRAIT/DESC";
            upgradeType.startItemLockedTerm = "META_INVENTORY/START/TRAIT/LOCKED";
            upgradeType.startItemUnlockedTerm = "META_INVENTORY/START/TRAIT/UNLOCKED";
            affectsPortrait = false;
            name = THORNS_ID;
            nameTerm = "NACU/TRAIT/THORNS/NAME";
            shortDescription = "NACU/TRAIT/THORNS/DESCSHORT";
            infoSprite = CustomSprites.Sprites["trait_thorns"];
            levels = new Level[1] { new Level() { cost = 0, description = "NACU/TRAIT/THORNS/DESC" } };
        }

        public override void OnAppliedToSquad(EnglishSquad squad, int upgradeLevel)
        {
            base.OnAppliedToSquad(squad, upgradeLevel);
            squad.onAgentCreated += AddThing;
        }

        public void AddThing(Agent agent)
        {
            if (!agent.attackResponders.Contains(this)) agent.attackResponders.Add(this);
        }

        public void ModifyAttack(ref Attack attack)
        {
            if (attack.monoAttacker is CloseCombatBrain attacker)
            {
                attacker.agent.DealDamage(new Attack(1.5f, 1f, 1f, -attack.direction, attack.pos, attacker, attacker.enSquad, "Sfx/English/Sword", ScriptableObjectSingleton<PrefabManager>.instance.hitEffect));
            }
        }
    }
}
