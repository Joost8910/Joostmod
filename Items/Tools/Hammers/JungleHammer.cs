using System;
using JoostMod.Projectiles.Melee;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace JoostMod.Items.Tools.Hammers
{
    public class JungleHammer : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Jungle Hammer");
        }
        public override void SetDefaults()
        {
            Item.damage = 22;
            Item.DamageType = DamageClass.Melee/* tModPorter Suggestion: Consider MeleeNoSpeed for no attack speed scaling */;
            Item.width = 58;
            Item.height = 58;
            Item.useTime = 17;
            Item.useAnimation = 26;
            Item.knockBack = 7;
            Item.value = 5400;
            Item.rare = ItemRarityID.Orange;
            Item.UseSound = SoundID.Item1;
            Item.hammer = 60;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.autoReuse = true;
        }
        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (Main.rand.NextBool(2))
            {
                Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.JunglePlants, player.velocity.X * 0.2f + player.direction * 3, player.velocity.Y * 0.2f, 0, default, 1.2f).noGravity = true;
            }
            if (player.ItemAnimationJustStarted)
            {
                player.ChangeDir(Math.Sign(Main.MouseWorld.X - player.Center.X));
            }
        }
        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            int damage = (int)(hit.SourceDamage * 0.2f);
            Vector2 pos = target.Hitbox.ClosestPointInRect(player.Center);

            Vector2 vel = new Vector2(hit.HitDirection * Main.rand.NextFloat(), player.gravity * (-1 - 3f * Main.rand.NextFloat()));
            float rotValue = 0.05f + Main.rand.NextFloat() * 0.05f;
            if (hit.Crit)
            {
                SoundEngine.PlaySound(SoundID.Grass.WithPitchOffset(-0.25f).WithVolumeScale(1.2f), pos);
                vel *= 1.5f;
                for (int i = 0; i < 4; i++)
                {
                    Projectile.NewProjectile(player.GetSource_OnHit(target), pos, vel, ProjectileID.BladeOfGrass, damage, 0, player.whoAmI, rotValue * Math.Sign(vel.X));
                    vel.X *= -0.75f;
                    vel.Y = player.gravity * (-1 - 2f * Main.rand.NextFloat());
                    for (int d = 0; d < 3; d++)
                    {
                        Dust.NewDustDirect(target.Hitbox.TopLeft(), target.Hitbox.Width, target.Hitbox.Height, DustID.JunglePlants, target.velocity.X, target.velocity.Y, 0, default, 1.5f);
                    }
                    rotValue = 0.05f + Main.rand.NextFloat() * 0.05f + i * 0.05f;
                }
            }
            else
            {
                SoundEngine.PlaySound(SoundID.Grass, pos);
                for (int i = 0; i < 2; i++)
                {
                    Projectile.NewProjectile(player.GetSource_OnHit(target), pos, vel, ProjectileID.BladeOfGrass, damage, 0, player.whoAmI, rotValue * Math.Sign(vel.X));
                    vel.X *= -0.75f;
                    vel.Y = player.gravity * (-1 - 2f * Main.rand.NextFloat());
                    for (int d = 0; d < 3; d++)
                    {
                        Dust.NewDustDirect(target.Hitbox.TopLeft(), target.Hitbox.Width, target.Hitbox.Height, DustID.JunglePlants, target.velocity.X, target.velocity.Y, 0, default, 1.25f);
                    }
                    rotValue = 0.05f + Main.rand.NextFloat() * 0.05f + i * 0.05f;
                }
            }
        }
        public override void OnHitPvp(Player player, Player target, Player.HurtInfo hurtInfo)
        {
            int damage = (int)(hurtInfo.SourceDamage * 0.2f);
            Vector2 pos = target.Hitbox.ClosestPointInRect(player.Center);

            SoundEngine.PlaySound(SoundID.Grass, pos);
            Vector2 vel = new Vector2(hurtInfo.HitDirection * Main.rand.NextFloat(), player.gravity * (-1 - 3f * Main.rand.NextFloat()));

            float rotValue = 0.05f + Main.rand.NextFloat() * 0.05f;
            for (int i = 0; i < 2; i++)
            {
                Projectile.NewProjectile(player.GetSource_OnHit(target), pos, vel, ProjectileID.BladeOfGrass, damage, 0, player.whoAmI, rotValue * Math.Sign(vel.X));
                vel.X *= -0.75f;
                vel.Y = player.gravity * (-1 - 2f * Main.rand.NextFloat());
                for (int d = 0; d < 3; d++)
                {
                    Dust.NewDustDirect(target.Hitbox.TopLeft(), target.Hitbox.Width, target.Hitbox.Height, DustID.JunglePlants, target.velocity.X, target.velocity.Y, 0, default, 1.25f);
                }
                rotValue = 0.05f + Main.rand.NextFloat() * 0.05f + i * 0.05f;
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.JungleSpores, 6)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}


