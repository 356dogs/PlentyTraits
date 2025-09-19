using BNAPI;
using Voxels.TowerDefense;
using Voxels.TowerDefense.upgrades;

namespace PlentyTraits
{
    public class CheaperClass : HeroTraitCheaperUpgrades
    {
        public static readonly string CHEAPERCLASS_ID = "Hero_Trait_CheaperClass";

        public CheaperClass()
        {
            Plugin.logger.LogInfo("CHEAPERCLASS CREATED");
            upgradeType = CreateInstance<HeroUpgradeType>();
            upgradeType.typeEnum = HeroUpgradeTypeEnum.Trait;
            upgradeType.canBeStartItem = true;
            upgradeType.unknownNameTerm = "META_INVENTORY/UNKNOWN/TRAIT/NAME";
            upgradeType.unknownDescriptionTerm = "META_INVENTORY/UNKNOWN/TRAIT/DESC";
            upgradeType.startItemLockedTerm = "META_INVENTORY/START/TRAIT/LOCKED";
            upgradeType.startItemUnlockedTerm = "META_INVENTORY/START/TRAIT/UNLOCKED";
            affectsPortrait = false;
            name = CHEAPERCLASS_ID;
            nameTerm = "NACU/TRAIT/CCLASS/NAME";
            shortDescription = "NACU/TRAIT/CCLASS/DESCSHORT";
            infoSprite = CustomSprites.Sprites["trait_cheaperclass"];
            levels = new Level[1] { new Level() { cost = 0, description = "NACU/TRAIT/CCLASS/DESC" } };
            discount = 0.4f;
            affectsType = HeroUpgradeTypeEnum.Class;
        }
    }
}
