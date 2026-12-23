using fourClassesMod.Common.Classes.Heretic;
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

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {

            var line = new TooltipLine(Mod, "LifeCost", lifeCost.ToString() + " life cost")
            {
                OverrideColor = new Color(255, 255, 255)
            };

            tooltips.Insert(5,line);
            
        }
        
        public override void UseAnimation(Player player)
        {
            HereticResourceHandler.HereticBleeds(player, lifeCost);
        }
    }
}
