using Microsoft.VisualBasic;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;

namespace fourClassesMod.Common.Classes.Heretic
{
    public class HereticResourceHandler : ModPlayer
    {
        public static void HereticBleeds(Player player, int damage) 
        {            
            player.Hurt(player.DeathByLocalization("hereticDeathMessages." + Main.rand.Next(4)), damage, 0, false, false, -1, false, 1000, 1000, 0f); 
        }

        public override void ResetEffects()
        {
            CardinalPlayer.lifeCostFlat = 0;
            CardinalPlayer.lifeCostMult = 1f;
        }
    } 
} 
