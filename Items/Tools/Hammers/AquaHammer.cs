//TODO: Make this cooler to compete with new Muramasa
using JoostMod.Projectiles.Melee;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace JoostMod.Items.Tools.Hammers
{
    public class AquaHammer : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Aqua Hammer");
        }
        public override void SetDefaults()
        {
            Item.damage = 28;
            Item.DamageType = DamageClass.Melee/* tModPorter Suggestion: Consider MeleeNoSpeed for no attack speed scaling */;
            Item.width = 48;
            Item.height = 48;
            Item.useTime = 14;
            Item.useAnimation = 28;
            Item.knockBack = 6.5f;
            Item.value = 5400;
            Item.rare = ItemRarityID.Green;
            Item.UseSound = SoundID.Item1;
            Item.hammer = 65;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.autoReuse = true;
        }
        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            Dust d = Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.DungeonWater, player.velocity.X * 0.2f + (float)(player.direction * 3), player.velocity.Y * 0.2f, 100, default(Color), 0.9f);
            d.noGravity = true;
            d.velocity *= 0.1f;
            if (player.ItemAnimationJustStarted)
            {
                player.ChangeDir(Math.Sign(Main.MouseWorld.X - player.Center.X));
            }
        }
        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            int damage = (int)(hit.SourceDamage * 0.75f);
            float kb = hit.Knockback;
            int c = hit.Crit ? 1 : 0;
            Vector2 pos = target.Hitbox.ClosestPointInRect(player.Center);
            pos.Y = target.position.Y + target.height - (22 * (hit.Crit ? 1.5f : 1));
            Vector2 vel = new Vector2(hit.HitDirection * 3, 0);
            if (c > 0)
            {
                SoundEngine.PlaySound(SoundID.Item21.WithPitchOffset(-0.5f).WithVolumeScale(1.25f), pos);
            }
            else
            {
                SoundEngine.PlaySound(SoundID.Item21.WithPitchOffset(-0.25f), pos);
            }
            Projectile.NewProjectileDirect(player.GetSource_OnHit(target), pos, vel, ModContent.ProjectileType<AquaWave>(), damage, kb, player.whoAmI, c, hit.HitDirection);
        }
        public override void OnHitPvp(Player player, Player target, Player.HurtInfo hurtInfo)
        {
            int damage = (int)(hurtInfo.SourceDamage * 0.75f);
            float kb = hurtInfo.Knockback;
            Vector2 pos = target.Hitbox.ClosestPointInRect(player.Center);
            Vector2 vel = new Vector2(hurtInfo.HitDirection * 3, 0);
            SoundEngine.PlaySound(SoundID.Item21.WithPitchOffset(-0.25f), pos);
            Projectile.NewProjectileDirect(player.GetSource_OnHit(target), pos, vel, ModContent.ProjectileType<AquaWave>(), damage, kb, player.whoAmI, 0, hurtInfo.HitDirection);
        }
        /*public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Bone, 30)
                .AddIngredient(ItemID.WaterCandle, 1)
                .AddTile(TileID.Anvils)
                .Register();
        }*/
    }
}


