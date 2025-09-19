using BNAPI;
using UnityEngine;
using Voxels.TowerDefense;
using Voxels.TowerDefense.Upgrades;

namespace PlentyTraits
{
    public class Regenerative : HeroUpgradeDefinition
    {
        public static readonly string REGENERATIVE_ID = "Hero_Trait_Regenerative";

        public Regenerative()
        {
            Plugin.logger.LogInfo("REGENERATIVE CREATED");
            upgradeType = CreateInstance<HeroUpgradeType>();
            upgradeType.typeEnum = HeroUpgradeTypeEnum.Trait;
            upgradeType.canBeStartItem = true;
            upgradeType.unknownNameTerm = "META_INVENTORY/UNKNOWN/TRAIT/NAME";
            upgradeType.unknownDescriptionTerm = "META_INVENTORY/UNKNOWN/TRAIT/DESC";
            upgradeType.startItemLockedTerm = "META_INVENTORY/START/TRAIT/LOCKED";
            upgradeType.startItemUnlockedTerm = "META_INVENTORY/START/TRAIT/UNLOCKED";
            affectsPortrait = false;
            name = REGENERATIVE_ID;
            nameTerm = "NACU/TRAIT/REGENERATIVE/NAME";
            shortDescription = "NACU/TRAIT/REGENERATIVE/DESCSHORT";
            infoSprite = CustomSprites.Sprites["trait_regenerative"];
            levels = new Level[1] { new Level() { cost = 0, description = "NACU/TRAIT/REGENERATIVE/DESC" } };
        }

        public override void OnAppliedToSquad(EnglishSquad squad, int upgradeLevel)
        {
            base.OnAppliedToSquad(squad, upgradeLevel);
            squad.heroAgent.GetOrAddComponent<SelfHealing>();
            squad.minionPrefab.GetOrAddComponent<SelfHealing>();

            ReplenishAbility upgrade = squad.upgradeManager.GetUpgrade<ReplenishAbility>();
            if (upgrade)
            {
                upgrade.BanAbility("NACU/HERO_TRAITS/REGENERATIVE/ABILITY_TOOLTIP", null, null);
            }
        }
    }

    public class SelfHealing : AgentComponent
    {
        public AgentState healing;
        public float healingRate = 0.001f;

        public SelfHealing() { }

        public override void Setup()
        {
            healing = new AgentState("SelfHealing", agent.aliveAndGrounded, true, false);
            healing.OnUpdate += delegate ()
            {
                agent.health = Mathf.Min(agent.maxHealth, agent.health + healingRate);
            };
        }
    }
}
