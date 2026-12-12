using JoostMod.Items.Materials;
using JoostMod.Projectiles.Melee;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace JoostMod.Items.Tools.Hammers
{
    public class TerraFirma : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Terra Firma");
        }
        public override void SetDefaults()
        {
            Item.damage = 140;
            Item.DamageType = DamageClass.Melee/* tModPorter Suggestion: Consider MeleeNoSpeed for no attack speed scaling */;
            Item.width = 92;
            Item.height = 84;
            Item.useTime = 6;
            Item.useAnimation = 22;
            Item.knockBack = 11;
            Item.value = 1000000;
            Item.rare = ItemRarityID.Yellow;
            Item.UseSound = SoundID.Item1;
            Item.hammer = 100;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.tileBoost = 4;
            Item.autoReuse = true;
            Item.useTurn = false;
        }
        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            Vector2 v = new Vector2(player.velocity.X * 0.2f + (float)(player.direction * 3), player.velocity.Y * 0.2f);
            if (Main.rand.Next(2) == 0)
            {
                Dust dust = Dust.NewDustDirect(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height, DustID.TerraBlade, v.X, v.Y, 100, default(Color), 1.1f);
                dust.noGravity = true;
                dust.velocity.X = dust.velocity.X / 2f;
                dust.velocity.Y = dust.velocity.Y / 2f;
                dust.velocity.X = dust.velocity.X + (player.direction * 2);
            }
        }
        public override bool? UseItem(Player player)/* tModPorter Suggestion: Return null instead of false */
        {
            /*if (player.itemAnimation <= Item.useTime)
            {
                if (player.velocity.Y == 0)
                {
                    SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, player.Center);
                    //SoundEngine.PlaySound(42, player.position, 207 + Main.rand.Next(3));
                    //I get a feeling my trackable sounds id list goes wrong somewhere. My gut says it uses the monk staff sounds
                    Projectile.NewProjectile(player.GetSource_ItemUse(Item), player.Center.X + 64 * player.direction * Item.scale, player.Center.Y - 40 * player.gravDir, 10f, 0f, ModContent.ProjectileType<TerraWave>(), Item.damage, Item.knockBack, player.whoAmI, player.gravDir);
                    Projectile.NewProjectile(player.GetSource_ItemUse(Item), player.Center.X + 64 * player.direction * Item.scale, player.Center.Y - 40 * player.gravDir, -10f, 0f, ModContent.ProjectileType<TerraWave>(), Item.damage, Item.knockBack, player.whoAmI, player.gravDir);
                }
                else
                {
                    SoundEngine.PlaySound(SoundID.DD2_MonkStaffSwing, player.Center);
                    //SoundEngine.PlaySound(42, player.position, 213 + Main.rand.Next(4));
                }
            }*/
            if (player.ItemAnimationJustStarted)
            {
                player.ChangeDir(Math.Sign(Main.MouseWorld.X - player.Center.X));
                if (player.controlUp)
                {
                    Vector2 vel = new Vector2(player.direction * Main.rand.NextFloat() * 8, (-1 + Main.rand.NextFloat() * -10) * player.gravDir);
                    vel += player.velocity;
                    int type = ModContent.ProjectileType<TerraNail>();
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
                if (p.active && p.type == ModContent.ProjectileType<TerraNail>())
                {
                    if (p.ai[0] == 0 && hitbox.Intersects(p.Hitbox) && (p.ai[2] >= 0 || p.owner != player.whoAmI))
                    {
                        //p.damage = player.GetWeaponDamage(Item);
                        //p.knockBack = player.GetWeaponKnockback(Item);

                        Vector2 dir = Vector2.Lerp(p.DirectionTo(Main.MouseWorld), player.DirectionTo(Main.MouseWorld), 0.5f);
                        dir.Normalize();
                        p.velocity = dir * 19 * player.GetWeaponAttackSpeed(Item);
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
                .AddIngredient<TrueNightsWrath>()
                .AddIngredient<TruePwnhammer>()
                .AddIngredient<BrokenHeroHammer>()
                .AddTile(TileID.MythrilAnvil)
                .Register();
            CreateRecipe()
                .AddIngredient<TrueBloodBreaker>()
                .AddIngredient<TruePwnhammer>()
                .AddIngredient<BrokenHeroHammer>()
                .AddTile(TileID.MythrilAnvil)
                .Register();

        }
    }
}


