using BepInEx;
using BepInEx.Logging;
using BNAPI;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace PlentyTraits
{
    [BepInDependency("nacu.bnapi")]
    [BepInPlugin("nacu.plentytraits", "Plenty Traits", VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        public static ManualLogSource logger;
        public const string VERSION = "1.0";
        public void OnEnable()
        {
            logger = Logger;

            // Custom sprites
            string AssemblyPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + "\\";
            CustomSprites.AddCustomSprite(AssemblyPath, "trait_axe");
            CustomSprites.AddCustomSprite(AssemblyPath, "trait_thorns");
            CustomSprites.AddCustomSprite(AssemblyPath, "trait_cheaperclass");
            CustomSprites.AddCustomSprite(AssemblyPath, "trait_regenerative");

            // Adding traits
            CustomTraits.RegisterTrait(ScriptableObject.CreateInstance<AxeThrower>(), AxeThrower.AXETHROWER_ID, true);
            CustomTraits.RegisterTrait(ScriptableObject.CreateInstance<Thorns>(), Thorns.THORNS_ID, false);
            CustomTraits.RegisterTrait(ScriptableObject.CreateInstance<Regenerative>(), Regenerative.REGENERATIVE_ID, false);
            CustomTraits.RegisterTrait(ScriptableObject.CreateInstance<CheaperClass>(), CheaperClass.CHEAPERCLASS_ID, true);

            // Subscribing into the event so it gets added at the correct time (*dont* call CustomText.AddCustomTerm here)
            CustomText.CustomTermsAdded += AddCustomTerms;

            // Make the banned replenish ability properly display the banned tooltip
            On.Voxels.TowerDefense.Upgrades.HouseTargetableAbility.GetNotificationTerm += HouseTargetableAbility_GetNotificationTerm;

            logger.LogInfo("Plenty Traits loaded");
        }

        private string HouseTargetableAbility_GetNotificationTerm(On.Voxels.TowerDefense.Upgrades.HouseTargetableAbility.orig_GetNotificationTerm orig, Voxels.TowerDefense.Upgrades.HouseTargetableAbility self, out string pn, out string pv)
        {
            if (self.isBanned)
            {
                string text;
                pv = (text = null);
                pn = text;
                return self.bannedTooltip;
            }
            return orig.Invoke(self, out pn, out pv);
        }

        // Adding the custom text so it displays and all
        private void AddCustomTerms()
        {
            CustomText.AddCustomTerm("NACU/TRAIT/AXE/NAME", "Axe Thrower");
            CustomText.AddCustomTerm("NACU/TRAIT/AXE/DESCSHORT", "Commander throws axes");
            CustomText.AddCustomTerm("NACU/TRAIT/AXE/DESC", "The commander throws axes.\nNumber and power of axes changes based on the squad level.");

            CustomText.AddCustomTerm("NACU/TRAIT/THORNS/NAME", "Thorns");
            CustomText.AddCustomTerm("NACU/TRAIT/THORNS/DESCSHORT", "Melee attackers get damaged back");
            CustomText.AddCustomTerm("NACU/TRAIT/THORNS/DESC", "All melee attackers get damaged back for a small amount.");

            CustomText.AddCustomTerm("NACU/TRAIT/CCLASS/NAME", "Quick Mastery");
            CustomText.AddCustomTerm("NACU/TRAIT/CCLASS/DESCSHORT", "Cheaper class upgrades");
            CustomText.AddCustomTerm("NACU/TRAIT/CCLASS/DESC", "This commander's class upgrades cost 40% less.");

            CustomText.AddCustomTerm("NACU/TRAIT/REGENERATIVE/NAME", "Medical Training");
            CustomText.AddCustomTerm("NACU/TRAIT/REGENERATIVE/DESCSHORT", "Units regenerate health");
            CustomText.AddCustomTerm("NACU/TRAIT/REGENERATIVE/DESC", "All units passively regenerate lost health.\nSquad can't replenish at houses.");
            CustomText.AddCustomTerm("NACU/HERO_TRAITS/REGENERATIVE/ABILITY_TOOLTIP", "Medical Training squads can't replenish.");
        }
    }
}