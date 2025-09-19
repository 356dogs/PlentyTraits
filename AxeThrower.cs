using BNAPI;
using Voxels.TowerDefense;
using Voxels.TowerDefense.Ballistics;

namespace PlentyTraits
{
    public class AxeThrower : HeroUpgradeDefinition
    {
        public static readonly string AXETHROWER_ID = "Hero_Trait_AxeThrower";

        public AxeThrower()
        {
            Plugin.logger.LogInfo("AXETHROWER CREATED");
            upgradeType = CreateInstance<HeroUpgradeType>();
            upgradeType.typeEnum = HeroUpgradeTypeEnum.Trait;
            upgradeType.canBeStartItem = true;
            upgradeType.unknownNameTerm = "META_INVENTORY/UNKNOWN/TRAIT/NAME";
            upgradeType.unknownDescriptionTerm = "META_INVENTORY/UNKNOWN/TRAIT/DESC";
            upgradeType.startItemLockedTerm = "META_INVENTORY/START/TRAIT/LOCKED";
            upgradeType.startItemUnlockedTerm = "META_INVENTORY/START/TRAIT/UNLOCKED";
            affectsPortrait = false;
            name = AXETHROWER_ID;
            nameTerm = "NACU/TRAIT/AXE/NAME";
            shortDescription = "NACU/TRAIT/AXE/DESCSHORT";
            infoSprite = CustomSprites.Sprites["trait_axe"];
            levels = new Level[1] { new Level() { cost = 0, description = "NACU/TRAIT/AXE/DESC" } };
        }

        public override void OnAppliedToSquad(EnglishSquad squad, int upgradeLevel)
        {
            base.OnAppliedToSquad(squad, upgradeLevel);
            squad.heroAgent.GetOrAddComponent<LineOfSight>();
            AxeThrowing axer = (LevelStateObjectReferences.dict["Viking_AxeThrower"] as VikingReference).viking.agent.GetComponent<AxeThrowing>();
            squad.heroAgent.gameObject.AddComponent<AxeThrowing>();
            var s = squad.heroAgent.GetComponent<AxeThrowing>();
            s.prepareSound = axer.prepareSound;
            s.throwingAxePrefab = axer.throwingAxePrefab;
            s.trajectoryUtility = axer.trajectoryUtility;
            s.attackSettings = axer.attackSettings;
            int l = squad.hero.squadLevel;
            switch (l)
            {
                case 0:
                    s.ammo = 5;
                    s.attackSettings.launchImpulse *= 0.9f;
                    break;
                case 1:
                    s.ammo = 8;
                    s.attackSettings.damage *= 1.33f;
                    s.attackSettings.knockback *= 1.33f;
                    s.attackSettings.stun *= 1.5f;
                    break;
                case 2:
                    s.ammo = 11;
                    s.attackSettings.damage *= 1.66f;
                    s.attackSettings.launchImpulse *= 1.1f;
                    s.attackSettings.knockback *= 1.66f;
                    s.attackSettings.stun *= 2f;
                    break;
                default:
                    s.ammo = 14;
                    s.attackSettings.damage *= 2f;
                    s.attackSettings.launchImpulse *= 1.2f;
                    s.attackSettings.knockback *= 2f;
                    s.attackSettings.stun *= 2.5f;
                    break;
            }
            s.Setup();
        }
    }
}
