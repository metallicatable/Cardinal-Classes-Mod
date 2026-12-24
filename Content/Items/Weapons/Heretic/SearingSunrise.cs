using fourClassesMod.Common; 
using fourClassesMod.Common.Classes.Heretic;
using Microsoft.Build.ObjectModelRemoting;
using Microsoft.Xna.Framework; 
using Steamworks; 
using Terraria; 
using Terraria.DataStructures; 
using Terraria.ID; 
using Terraria.Localization; 
using Terraria.ModLoader; 
 
namespace fourClassesMod.Content.Items.Weapons.Heretic 
{
    internal class SearingSunrise : HereticWeapon
    {

        public override string Texture => $"fourClassesMod/Sprites/Weapons/SearingSunrise";

        public override void SetDefaults()
        {
            Item.damage = 60;
            Item.knockBack = 4f;
            Item.useStyle = ItemUseStyleID.Swing; // Makes the player do the proper arm motion 
            Item.useAnimation = 60;
            Item.useTime = 60;
            Item.width = 32;
            Item.height = 32;
            Item.UseSound = SoundID.Item1;
            Item.DamageType = ModContent.GetInstance<HereticDamageClass>();
            Item.noMelee = true; // The projectile will do the damage and not the item 
            Item.rare = ItemRarityID.White;
            Item.shoot = ModContent.ProjectileType<SearingSunriseProjectile>();
            Item.noUseGraphic = true;
            Item.shootSpeed = 16f; // This value bleeds into the behavior of the projectile as velocity, keep that in mind when tweaking values 
        }

        public override int lifeCost => 100;

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (player.statLife != player.statLifeMax2)
            {
                type = ModContent.ProjectileType<SearingSunriseProjectile2>();
            }
        }


        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.HellstoneBar, 12) 
                .AddIngredient(ItemID.Obsidian, 8)  
                .AddTile(TileID.Anvils) 
                .Register(); 
        }
    }

    public class SearingSunriseProjectile : ModProjectile
    {
        public override string Texture => $"fourClassesMod/Sprites/Projectiles/SearingSunrise";
        public override void SetDefaults()
        {
            AIType = ProjectileID.Bullet;
            Projectile.penetrate = -1; // The projectile will hit one enemy before disappearing
            Projectile.timeLeft = 20;
            Projectile.friendly = true; // Can the projectile deal damage to enemies?
            Projectile.hostile = false; // Can the projectile deal damage to the player?
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation(); // make the projectile face the direction it's moving

            Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0f, 0f, 100, default(Color), 1.5f);
        }
        public override void OnKill(int timeLeft)
        {

            Vector2 randomVelocity = Projectile.velocity ;
            randomVelocity = randomVelocity.RotatedBy(MathHelper.ToRadians(-22)); // Randomly rotate the velocity by up to 45 degrees

            for (int i = 0; i < 4; i++)
            {
                Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), Projectile.Center, randomVelocity, ModContent.ProjectileType<SearingSunriseBoltProjectile>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                randomVelocity = randomVelocity.RotatedBy(MathHelper.ToRadians(12)); // Randomly rotate the velocity by up to 45 degrees
            }
        }

    }

    public class SearingSunriseProjectile2 : ModProjectile
    {
        public override string Texture => $"fourClassesMod/Sprites/Projectiles/SearingSunrise";
        public override void SetDefaults()
        {
            AIType = ProjectileID.Bullet;
            Projectile.penetrate = -1; // The projectile will hit one enemy before disappearing
            Projectile.timeLeft = 20;
            Projectile.friendly = true; // Can the projectile deal damage to enemies?
            Projectile.hostile = false; // Can the projectile deal damage to the player?
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation(); // make the projectile face the direction it's moving

            Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0f, 0f, 100, default(Color), 1.5f);
        }
    }

    public class SearingSunriseBoltProjectile : ModProjectile
    {
        public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.TopazBolt}";
        public override void SetDefaults()
        {
            Projectile.width = 8; // The width of projectile hitbox
            Projectile.height = 8; // The height of projectile hitbox

            Projectile.penetrate = 1; // The projectile will hit one enemy before disappearing
            Projectile.timeLeft = 90;
            Projectile.friendly = true; // Can the projectile deal damage to enemies?
            Projectile.hostile = false; // Can the projectile deal damage to the player?
            Projectile.ignoreWater = true; // Does the projectile's speed be influenced by water?
            Projectile.light = 1f; // How much light emit around the projectile
            Projectile.timeLeft = 600; // The live time for the projectile (60 = 1 second, so 600 is 10 seconds)
        }

        private NPC HomingTarget
        {
            get => Projectile.ai[0] == 0 ? null : Main.npc[(int)Projectile.ai[0] - 1];
            set
            {
                Projectile.ai[0] = value == null ? 0 : value.whoAmI + 1;
            }
        }

        public ref float DelayTimer => ref Projectile.ai[1];

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
        }


        public override void AI()
        {
            float maxDetectRadius = 800f; // The maximum radius at which a projectile can detect a target

            // A short delay to homing behavior after being fired
            if (DelayTimer < 10)
            {
                DelayTimer += 1;
                return;
            }

            // First, we find a homing target if we don't have one
            if (HomingTarget == null)
            {
                HomingTarget = FindClosestNPC(maxDetectRadius);
            }

            // If we have a homing target, make sure it is still valid. If the NPC dies or moves away, we'll want to find a new target
            if (HomingTarget != null && !IsValidTarget(HomingTarget))
            {
                HomingTarget = null;
            }

            // If we don't have a target, don't adjust trajectory
            if (HomingTarget == null)
                return;

            // If found, we rotate the projectile velocity in the direction of the target.
            // We only rotate by 3 degrees an update to give it a smooth trajectory. Increase the rotation speed here to make tighter turns
            float length = Projectile.velocity.Length();
            float targetAngle = Projectile.AngleTo(HomingTarget.Center);
            Projectile.velocity = Projectile.velocity.ToRotation().AngleTowards(targetAngle, MathHelper.ToRadians(15)).ToRotationVector2() * length;
            Projectile.rotation = Projectile.velocity.ToRotation();
        }

        // Finding the closest NPC to attack within maxDetectDistance range
        // If not found then returns null
        public NPC FindClosestNPC(float maxDetectDistance)
        {
            NPC closestNPC = null;

            // Using squared values in distance checks will let us skip square root calculations, drastically improving this method's speed.
            float sqrMaxDetectDistance = maxDetectDistance * maxDetectDistance;

            // Loop through all NPCs
            foreach (var target in Main.ActiveNPCs)
            {
                // Check if NPC able to be targeted.
                if (IsValidTarget(target))
                {
                    // The DistanceSquared function returns a squared distance between 2 points, skipping relatively expensive square root calculations
                    float sqrDistanceToTarget = Vector2.DistanceSquared(target.Center, Projectile.Center);

                    // Check if it is within the radius
                    if (sqrDistanceToTarget < sqrMaxDetectDistance)
                    {
                        sqrMaxDetectDistance = sqrDistanceToTarget;
                        closestNPC = target;
                    }
                }
            }

            return closestNPC;
        }

        public bool IsValidTarget(NPC target)
        {
            // This method checks that the NPC is:
            // 1. active (alive)
            // 2. chaseable (e.g. not a cultist archer)
            // 3. max life bigger than 5 (e.g. not a critter)
            // 4. can take damage (e.g. moonlord core after all it's parts are downed)
            // 5. hostile (!friendly)
            // 6. not immortal (e.g. not a target dummy)
            // 7. doesn't have solid tiles blocking a line of sight between the projectile and NPC
            return target.CanBeChasedBy() && Collision.CanHit(Projectile.Center, 1, 1, target.position, target.width, target.height);
        }
    }
}

