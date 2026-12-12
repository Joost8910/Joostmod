using JoostMod.Projectiles.Melee;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace JoostMod.Items.Tools.Hammers
{
    public class TruePwnhammer : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("True Pwnhammer");
        }
        public override void SetDefaults()
        {
            Item.damage = 99;
            Item.DamageType = DamageClass.Melee/* tModPorter Suggestion: Consider MeleeNoSpeed for no attack speed scaling */;
            Item.width = 68;
            Item.height = 68;
            Item.useTime = 12;
            Item.useAnimation = 24;
            Item.knockBack = 9;
            Item.value = 500000;
            Item.rare = ItemRarityID.Yellow;
            Item.UseSound = SoundID.Item1;
            Item.hammer = 90;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.tileBoost = 2;
            Item.autoReuse = true;
        }
        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            Vector2 v = new Vector2(player.velocity.X * 0.2f + (float)(player.direction * 3), player.velocity.Y * 0.2f);
            if (Main.rand.Next(4) == 0)
            {
                Dust dust = Dust.NewDustDirect(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height, DustID.Enchanted_Gold, v.X, v.Y, 100, default(Color), 1.1f);
                dust.noGravity = true;
                dust.velocity.X = dust.velocity.X / 2f;
                dust.velocity.Y = dust.velocity.Y / 2f;
                dust.velocity.X = dust.velocity.X + (player.direction * 2);
            }
            if (Main.rand.Next(3) == 0)
            {
                v *= 0.5f;
                Dust pink = Dust.NewDustDirect(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height, DustID.FireworksRGB, v.X, v.Y, 100, Color.Lerp(Color.HotPink, Color.White, Main.rand.NextFloat() * 0.3f), 0.4f);
                pink.fadeIn = 0.4f + Main.rand.NextFloat() * 0.15f;
                pink.noGravity = true;
                Dust gold = Dust.NewDustDirect(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height, DustID.FireworksRGB, v.X, v.Y, 100, Color.Lerp(Color.Gold, Color.White, Main.rand.NextFloat() * 0.3f), 0.4f);
                gold.fadeIn = 0.4f + Main.rand.NextFloat() * 0.15f;
                gold.noGravity = true;
            }
        }
        public override bool? UseItem(Player player)/* tModPorter Suggestion: Return null instead of false */
        {
            /*if (player.itemAnimation <= Item.useTime)
            {
                if (player.velocity.Y == 0)
                {
                    SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, player.Center);
                    Projectile.NewProjectile(player.GetSource_ItemUse(Item), player.Center.X + 50 * player.direction * Item.scale, player.Center.Y - 40 * player.gravDir, 3f * player.direction, 0f, ModContent.ProjectileType<LightWave>(), Item.damage, Item.knockBack, player.whoAmI, player.gravDir);
                }
                else
                {
                    SoundEngine.PlaySound(SoundID.DD2_MonkStaffSwing, player.Center);
                }
            }*/
            if (player.ItemAnimationJustStarted)
            {
                player.ChangeDir(Math.Sign(Main.MouseWorld.X - player.Center.X));
                if (player.controlUp)
                {
                    Vector2 vel = new Vector2(player.direction * Main.rand.NextFloat() * 6, (-1 + Main.rand.NextFloat() * -8) * player.gravDir);
                    vel += player.velocity;
                    int type = ModContent.ProjectileType<PwnNail>();
                    int damage = player.GetWeaponDamage(Item);
                    float kb = player.GetWeaponKnockback(Item);
                    Projectile.NewProjectile(player.GetSource_ItemUse(Item), player.Center, vel, type, damage, kb, player.whoAmI);

                    Item.noMelee = true;
                    Item.noUseGraphic = true;
                    Item.useStyle = ItemUseStyleID.HoldUp;
                    return true;
                }
                else
                {
                    Item.noMelee = false;
                    Item.noUseGraphic = false;
                    Item.useStyle = ItemUseStyleID.Swing;
                    return true;
                }
            }
            return null;
        }
        public override void UseItemHitbox(Player player, ref Rectangle hitbox, ref bool noHitbox)
        {            
            foreach (Projectile p in Main.ActiveProjectiles)
            {
                if (p.active && p.type == ModContent.ProjectileType<PwnNail>())
                {
                    if (p.ai[0] == 0 && hitbox.Intersects(p.Hitbox) && (p.ai[2] >= 0 || p.owner != player.whoAmI))
                    {
                        //p.damage = player.GetWeaponDamage(Item);
                        //p.knockBack = player.GetWeaponKnockback(Item);

                        Vector2 dir = Vector2.Lerp(p.DirectionTo(Main.MouseWorld), player.DirectionTo(Main.MouseWorld), 0.5f);
                        dir.Normalize();
                        p.velocity = dir * 16 * player.GetWeaponAttackSpeed(Item);
                        p.owner = player.whoAmI;
                        SoundEngine.PlaySound(SoundID.Tink.WithPitchOffset(-0.25f), p.Center);
                        p.ai[2] = -1;
                        p.netUpdate = true;
                        break;
                    }
                }
            }
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Pwnhammer)
                .AddIngredient(ItemID.ChlorophyteBar, 24)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}


