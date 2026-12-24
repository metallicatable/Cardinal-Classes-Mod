using fourClassesMod.Common.Classes.Heretic;
using fourClassesMod.Content.Items.Lore;
using fourClassesMod.Content.Prefixes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Default;

namespace fourClassesMod.Common
{
    public class CardinalPlayer : ModPlayer
    {
        #region Heretic Variables
        public static float lifeCostMult = 1f;
        public static int lifeCostFlat = 0;
        #endregion

        #region Heretic Functions
        public override void ResetEffects()
        {
            lifeCostFlat = 0;
            lifeCostMult = 1f;
        }
       
        #endregion

        #region Inventory Management
        public override IEnumerable<Item> AddStartingItems(bool mediumCoreDeath)
        {
            if (!mediumCoreDeath)
            {
                return [
                    new Item(ModContent.ItemType<theCultist>(), 1),
                    new Item(ModContent.ItemType<theDruid>(), 1),
                    new Item(ModContent.ItemType<theHeretic>(), 1),
                    new Item(ModContent.ItemType<theBarbarian>(), 1),

                ];
            }

            else return null;

        }
        #endregion        


    }
}

