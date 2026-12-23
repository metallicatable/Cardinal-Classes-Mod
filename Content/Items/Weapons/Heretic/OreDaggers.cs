using fourClassesMod.Common.Classes.Heretic;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace fourClassesMod.Content.Items.Weapons.Heretic
{
    public class WoodenDagger : HereticWeapon
    {
        public override string Texture => $"fourClassesMod/Sprites/Weapons/WoodenDagger";

        public override void SetDefaults()
        {
            Item.damage = 5;
            Item.useTime = 25;
            Item.useAnimation = 25;
            Item.useStyle = ItemUseStyleID.HiddenAnimation;
            Item.DamageType = ModContent.GetInstance<HereticDamageClass>();
            Item.rare = ItemRarityID.White;
            Item.knockBack = 1f;
            Item.height = 42;
            Item.width = 42;
            Item.noMelee = true;
            Item.shoot = ModContent.ProjectileType<WoodenDaggerProjectile>();
            Item.shootSpeed = 8f;
        }
    }

    public class WoodenDaggerProjectile : ModProjectile
    {
        public override string Texture => $"fourClassesMod/Sprites/Weapons/WoodenDagger";
        public override void SetDefaults()
        {
            Projectile.timeLeft = 300;
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
        }
        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4; // make the projectile face the direction it's moving

            Projectile.velocity.Y += 0.04f;

            if (Projectile.velocity.Y > 16f)
            {
                Projectile.velocity.Y = 16f;
            }
            Dust.NewDust(Projectile.position, 12, 12, DustID.Torch);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, 120);
        }
    }

    public class TinDagger : HereticWeapon
    {
        public override string Texture => $"fourClassesMod/Sprites/Weapons/TinDagger";
        public override int lifeCost => 2;
        public override void SetDefaults()
        {
            Item.damage = 5;
            Item.useTime = 25;
            Item.useAnimation = 25;
            Item.useStyle = ItemUseStyleID.HiddenAnimation;
            Item.DamageType = ModContent.GetInstance<HereticDamageClass>();
            Item.rare = ItemRarityID.White;
            Item.knockBack = 1f;
            Item.height = 42;
            Item.width = 42;
            Item.noMelee = true;
            Item.shoot = ModContent.ProjectileType<TinDaggerProjectile>();
            Item.shootSpeed = 10f;
        }
    }

    public class TinDaggerProjectile : ModProjectile
    {
        public override string Texture => $"fourClassesMod/Sprites/Weapons/TinDagger";

        public override void SetDefaults()
        {
            Projectile.timeLeft = 300;
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
        }
        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4; // make the projectile face the direction it's moving

            Projectile.velocity.Y += 0.1f;

            if (Projectile.velocity.Y > 16f)
            {
                Projectile.velocity.Y = 16f;
            }
        }
    }

    public class CopperDagger : HereticWeapon
    {
        public override string Texture => $"fourClassesMod/Sprites/Weapons/CopperDagger";
        public override int lifeCost => 2;
        public override void SetDefaults()
        {
            Item.damage = 5;
            Item.useTime = 25;
            Item.useAnimation = 25;
            Item.useStyle = ItemUseStyleID.HiddenAnimation;
            Item.DamageType = ModContent.GetInstance<HereticDamageClass>();
            Item.rare = ItemRarityID.White;
            Item.knockBack = 1f;
            Item.height = 42;
            Item.width = 42;
            Item.noMelee = true;
            Item.shoot = ModContent.ProjectileType<CopperDaggerProjectile>();
            Item.shootSpeed = 10f;
        }
    }

    public class CopperDaggerProjectile : ModProjectile
    {
        public override string Texture => $"fourClassesMod/Sprites/Weapons/CopperDagger";
        public override void SetDefaults()
        {
            Projectile.timeLeft = 300;
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
        }
        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4; // make the projectile face the direction it's moving

            Projectile.velocity.Y += 0.1f;

            if (Projectile.velocity.Y > 16f)
            {
                Projectile.velocity.Y = 16f;
            }
        }
    }

    public class SilverDagger : HereticWeapon   
    {
        public override string Texture => $"fourClassesMod/Sprites/Weapons/SilverDagger";
        public override int lifeCost => 3;
        public override void SetDefaults()
        {
            Item.damage = 5;
            Item.useTime = 25;
            Item.useAnimation = 25;
            Item.useStyle = ItemUseStyleID.HiddenAnimation;
            Item.DamageType = ModContent.GetInstance<HereticDamageClass>();
            Item.rare = ItemRarityID.White;
            Item.knockBack = 1f;
            Item.height = 42;
            Item.width = 42;
            Item.noMelee = true;
            Item.shoot = ModContent.ProjectileType<SilverDaggerProjectile>();
            Item.shootSpeed = 9f;
        }
    }

    public class SilverDaggerProjectile : ModProjectile
    {
        public override string Texture => $"fourClassesMod/Sprites/Weapons/SilverDagger";

        public override void SetDefaults()
        {
            Projectile.penetrate = 2;
            Projectile.timeLeft = 300;
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
        }
        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4; // make the projectile face the direction it's moving

            Projectile.velocity.Y += 0.1f;


            if (Projectile.velocity.Y > 16f)
            {
                Projectile.velocity.Y = 16f;
            }
        }


    }

    public class TungstenDagger : HereticWeapon
    {
        public override string Texture => $"fourClassesMod/Sprites/Weapons/TungstenDagger";
        public override int lifeCost => 3;
        public override void SetDefaults()
        {
            Item.damage = 5;
            Item.useTime = 25;
            Item.useAnimation = 25;
            Item.useStyle = ItemUseStyleID.HiddenAnimation;
            Item.DamageType = ModContent.GetInstance<HereticDamageClass>();
            Item.rare = ItemRarityID.White;
            Item.knockBack = 1f;
            Item.height = 42;
            Item.width = 42;
            Item.noMelee = true;
            Item.shoot = ModContent.ProjectileType<TungstenDaggerProjectile>();
            Item.shootSpeed = 9f;
        }
    }

    public class TungstenDaggerProjectile : ModProjectile
    {
        public override string Texture => $"fourClassesMod/Sprites/Weapons/TungstenDagger";
        public override void SetDefaults()
        {
            Projectile.penetrate = 2;
            Projectile.timeLeft = 300;
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
        }
        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4; // make the projectile face the direction it's moving

            Projectile.velocity.Y += 0.1f;

            if (Projectile.velocity.Y > 16f)
            {
                Projectile.velocity.Y = 16f;
            }
        }


    }

    public class GoldDagger : HereticWeapon
    {
        public override string Texture => $"fourClassesMod/Sprites/Weapons/GoldDagger";
        public override int lifeCost => 4;
        public override void SetDefaults()
        {
            Item.damage = 5;
            Item.useTime = 25;
            Item.useAnimation = 25;
            Item.useStyle = ItemUseStyleID.HiddenAnimation;
            Item.DamageType = ModContent.GetInstance<HereticDamageClass>();
            Item.rare = ItemRarityID.White;
            Item.knockBack = 1f;
            Item.height = 42;
            Item.width = 42;
            Item.noMelee = true;
            Item.shoot = ModContent.ProjectileType<GoldDaggerProjectile>();
            Item.shootSpeed = 14f;
        }
    }

    public class GoldDaggerProjectile : ModProjectile
    {
        public override string Texture => $"fourClassesMod/Sprites/Weapons/GoldDagger";
        public override void SetDefaults()
        {
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
        }
        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4; // make the projectile face the direction it's moving
        }


    }

    public class PlatinumDagger : HereticWeapon
    {
        public override string Texture => $"fourClassesMod/Sprites/Weapons/PlatinumDagger";

        public override int lifeCost => 4;
        public override void SetDefaults()
        {
            Item.damage = 10;
            Item.useTime = 25;
            Item.useAnimation = 25;
            Item.useStyle = ItemUseStyleID.HiddenAnimation;
            Item.DamageType = ModContent.GetInstance<HereticDamageClass>();
            Item.rare = ItemRarityID.White;
            Item.knockBack = 1f;
            Item.height = 42;
            Item.width = 42;
            Item.noMelee = true;
            Item.shoot = ModContent.ProjectileType<PlatinumDaggerProjectile>();
            Item.shootSpeed = 14f;
        }
    }

    public class PlatinumDaggerProjectile : ModProjectile
    {
        public override string Texture => $"fourClassesMod/Sprites/Weapons/PlatinumDagger";
        public override void SetDefaults()
        {
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
            Projectile.width = 20;
            Projectile.height = 20;
        }
        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4; // make the projectile face the direction it's moving
        }


    }
}
