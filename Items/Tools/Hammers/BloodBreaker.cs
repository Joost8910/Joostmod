//TODO: Make cool like new Night's Edge
using JoostMod.Projectiles.Melee;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace JoostMod.Items.Tools.Hammers
{
    public class BloodBreaker : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Blood Breaker");
        }
        public override void SetDefaults()
        {
            Item.damage = 50;
            Item.DamageType = DamageClass.Melee/* tModPorter Suggestion: Consider MeleeNoSpeed for no attack speed scaling */;
            Item.width = 50;
            Item.height = 50;
            Item.useTime = 12;
            Item.useAnimation = 36;
            Item.knockBack = 7;
            Item.value = 54000;
            Item.rare = ItemRarityID.Orange;
            Item.UseSound = SoundID.Item1;
            Item.hammer = 80;
            Item.tileBoost = 1;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.autoReuse = true;
        }
        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (Main.rand.NextBool(5))
            {
                Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.CrimtaneWeapons, player.direction * 1.5f, 0, 150, default, 1.5f);
            }
            Dust d = Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.CrimsonTorch, player.velocity.X * 0.2f + player.direction * 3, player.velocity.Y * 0.2f, 100, default, 1.25f);
            d.noGravity = true;
            d.velocity /= 2f;
            if (player.ItemAnimationJustStarted)
            {
                player.ChangeDir(Math.Sign(Main.MouseWorld.X - player.Center.X));
            }
        }
        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            int damage = damageDone;
            float scale = 0.8f * Item.scale;
            int c = hit.Crit ? 1 : 0;
            Vector2 pos = target.Hitbox.ClosestPointInRect(player.Center);
            if (c > 0)
            {
                SoundEngine.PlaySound(SoundID.Item145.WithPitchOffset(-0.75f).WithVolumeScale(0.75f), pos);
            }
            else
            {
                SoundEngine.PlaySound(SoundID.Item144.WithPitchOffset(-0.5f).WithVolumeScale(0.5f), pos);
            }
            Projectile P = Projectile.NewProjectileDirect(player.GetSource_OnHit(target), pos, Vector2.Zero, ModContent.ProjectileType<BloodEcho>(), damage, 0, player.whoAmI, scale, c);
            P.localNPCImmunity[target.whoAmI] = -1;
        }
        public override void OnHitPvp(Player player, Player target, Player.HurtInfo hurtInfo)
        {
            int damage = hurtInfo.Damage;
            float scale = 0.8f * Item.scale;
            Vector2 pos = target.Hitbox.ClosestPointInRect(player.Center);
            SoundEngine.PlaySound(SoundID.Item144.WithPitchOffset(-0.5f).WithVolumeScale(0.5f), pos);
            Projectile.NewProjectile(player.GetSource_OnHit(target), pos, Vector2.Zero, ModContent.ProjectileType<BloodEcho>(), damage, 0, player.whoAmI, scale);
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.MoltenHamaxe)
                .AddIngredient<AquaHammer>()
                .AddIngredient<JungleHammer>()
                .AddIngredient(ItemID.FleshGrinder)
                .AddTile(TileID.DemonAltar)
                .Register();
        }
    }
}


