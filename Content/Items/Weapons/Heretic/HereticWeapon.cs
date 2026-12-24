using fourClassesMod.Common;
using fourClassesMod.Common.Classes.Druid;
using fourClassesMod.Common.Classes.Heretic;
using fourClassesMod.Content.Prefixes;
using JetBrains.Annotations;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace fourClassesMod.Content.Items.Weapons.Heretic
{
    public class HereticWeapon : ModItem
    {


        public override string Texture => $"Terraria/Images/Item_{ItemID.IronBroadsword}";

        public override bool WeaponPrefix() => true;

        public virtual int lifeCost => 0;

        public static LocalizedText lifeCostTooltip { get; private set; }

        public override void SetStaticDefaults()
        {
            lifeCostTooltip = this.GetLocalization("LifeCost");
        }


        public override void ModifyTooltips(List<TooltipLine> tooltips) // Actually updates every frame
        {
            float iLCM = 1;//internalLifeCostMult
            if (Item.prefix == ModContent.PrefixType<DoubleEdged>())
            {
                iLCM = 1.2f;
            }
            if (Item.prefix == ModContent.PrefixType<Safe>())
            {
                iLCM = 0.75f;
            }
            if (Item.prefix == ModContent.PrefixType<Draining>())
            {
                iLCM = 1.3f;
            }
            if (Item.prefix == ModContent.PrefixType<Visceral>())
            {
                iLCM = 0.85f;
            }
            if (Item.prefix == ModContent.PrefixType<Painful>())
            {
                iLCM = 1.3f;
            }


            int updatedLifeCost = (int)((lifeCost * CardinalPlayer.lifeCostMult) * iLCM) + CardinalPlayer.lifeCostFlat;
            var line = new TooltipLine(Mod, "LifeCost", updatedLifeCost.ToString() + " life cost")
            {
                OverrideColor = new Color(255, 255, 255)
            };

            tooltips.Insert(5,line);
            
        }
        
        public override void UseAnimation(Player player)
        {
            float iLCM = 1;//internalLifeCostMult
            if (Item.prefix == ModContent.PrefixType<DoubleEdged>())
            {
                iLCM = 1.2f;
            }
            if (Item.prefix == ModContent.PrefixType<Safe>())
            {
                iLCM = 0.75f;
            }
            if (Item.prefix == ModContent.PrefixType<Draining>())
            {
                iLCM = 1.3f;
            }
            if (Item.prefix == ModContent.PrefixType<Visceral>())
            {
                iLCM = 0.85f;
            }
            if (Item.prefix == ModContent.PrefixType<Painful>())
            {
                iLCM = 1.3f;
            }
            int updatedLifeCost = (int)((lifeCost * CardinalPlayer.lifeCostMult) * iLCM) + CardinalPlayer.lifeCostFlat;
            HereticResourceHandler.HereticBleeds(player, updatedLifeCost);
        }
    }
}
