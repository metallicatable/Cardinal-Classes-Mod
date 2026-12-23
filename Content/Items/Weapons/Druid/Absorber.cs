using fourClassesMod.Common.Classes.Druid;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace fourClassesMod.Content.Items.Weapons.Druid
{
    internal class Absorber : DruidWeapon
    {
        
        public override string Texture => $"Terraria/Images/Item_{ItemID.LeadBroadsword}";

        public override void SetDefaults()
        {
            Item.damage = 10;
            Item.knockBack = 4f;
            Item.useStyle = ItemUseStyleID.Swing; // Makes the player do the proper arm motion
            Item.useAnimation = 5;
            Item.useTime = 5;
            Item.width = 32;
            Item.height = 32;
            Item.UseSound = SoundID.Item1;
            Item.DamageType = ModContent.GetInstance<DruidDamageClass>();
            Item.autoReuse = false;
            Item.noMelee = true; // The projectile will do the damage and not the item
            energyCost = 100;
            Item.rare = ItemRarityID.White;
            Item.shoot = ProjectileID.PurificationPowder;

            Item.shootSpeed = 8f; // This value bleeds into the behavior of the projectile as velocity, keep that in mind when tweaking values
        }

        // Make sure you can't use the item if you don't have enough resource

        public override bool AltFunctionUse(Player player)
        {
            return true;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            var energyPlayer = player.GetModPlayer<EnergyPlayer>();

            if (player.altFunctionUse == 2)
            {
                if (energyPlayer.EnergyCurrent >= energyCost)
                {
                    if (player.statLife < player.statLifeMax2)
                    {
                        player.statLife += 10; // Heal the player by 10 health
                        energyPlayer.EnergyCurrent -= energyCost;
                    }
                    return false;

                }
                else
                {
                    return false;
                }
            }
            else
            {
                type = ModContent.ProjectileType<AbsorberBolt>();

                FastAttack(player, source, position, velocity, type, damage, knockback, player.whoAmI);
                return false;

            }

            return false;
        }
    }

    public class AbsorberBolt : DruidProjectile
    {
        public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.GreenLaser}";
        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<DruidDamageClass>();
            Projectile.penetrate = 1; // This makes the projectile disappear after hitting an enemy once
            Projectile.timeLeft = 600; // The projectile will last for 10 seconds if it doesn't hit anything
            energyGain = 10;
        }
       
    }
}