using JoostMod.Items.Materials;
using JoostMod.Projectiles.Melee;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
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
            Item.useTime = 7;
            Item.useAnimation = 28;
            Item.knockBack = 11;
            Item.value = 1000000;
            Item.rare = ItemRarityID.Yellow;
            Item.UseSound = SoundID.Item1;
            Item.hammer = 100;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.tileBoost = 4;
            Item.autoReuse = true;
            Item.useTurn = false;
            Item.noMelee = true;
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
            if (player.ItemAnimationJustStarted)
            {
                player.ChangeDir(Math.Sign(Main.MouseWorld.X - player.Center.X));
                if (player.controlUp)
                {
                    Vector2 vel = new Vector2(player.direction * Main.rand.NextFloat() * 9, (-1 + Main.rand.NextFloat() * -12) * player.gravDir);
                    vel += player.velocity;
                    int type = ModContent.ProjectileType<TerraNail>();
                    int damage = player.GetWeaponDamage(Item);
                    float kb = player.GetWeaponKnockback(Item);
                    Projectile.NewProjectile(player.GetSource_ItemUse(Item), player.Center, vel, type, damage, kb, player.whoAmI);

                    Item.noUseGraphic = true;
                    Item.useStyle = ItemUseStyleID.HoldUp;
                    player.itemAnimation = (int)(player.itemAnimationMax * 0.8f);
                    return true;
                }
                else
                {
                    Item.noUseGraphic = false;
                    Item.useStyle = ItemUseStyleID.Swing;


                    Vector2 vel = new Vector2(player.direction, 0);
                    int type = ModContent.ProjectileType<TerraFirmaSwing>();
                    int damage = player.GetWeaponDamage(Item);
                    float kb = player.GetWeaponKnockback(Item);
                    float scale = player.GetAdjustedItemScale(Item) * 1.2f;
                    Projectile.NewProjectile(player.GetSource_ItemUse(Item), player.MountedCenter, vel, type, damage, kb, player.whoAmI, player.direction * player.gravDir, player.itemAnimationMax, scale);

                    return true;
                }
            }
            return null;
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
    public class TerraFirmaSwing : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_984";
        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.TerraBlade2);
            AIType = ProjectileID.TerraBlade2;
        }
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            foreach (Projectile p in Main.ActiveProjectiles)
            {
                if (p.active && p.type == ModContent.ProjectileType<TerraNail>())
                {
                    if (p.ai[0] == 0 && Projectile.Colliding(Projectile.Hitbox, p.Hitbox) && (p.ai[2] >= 0 || p.owner != player.whoAmI))
                    {
                        //p.damage = player.GetWeaponDamage(Item);
                        //p.knockBack = player.GetWeaponKnockback(Item);

                        Vector2 dir = Vector2.Lerp(p.DirectionTo(Main.MouseWorld), player.DirectionTo(Main.MouseWorld), 0.5f);
                        dir.Normalize();
                        p.velocity = dir * 19 * player.GetAttackSpeed(DamageClass.Melee);
                        p.owner = player.whoAmI;
                        SoundEngine.PlaySound(SoundID.Tink.WithPitchOffset(-0.25f), p.Center);
                        p.ai[2] = -1;
                        p.netUpdate = true;
                        break;
                    }
                }
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.penetrate == Projectile.maxPenetrate)
            {
                Player player = Main.player[Projectile.owner];
                int damage = damageDone;
                float scale = 1.35f * player.GetAdjustedItemScale(player.HeldItem);
                int c = hit.Crit ? 1 : 0;
                Vector2 pos = target.Hitbox.ClosestPointInRect(Projectile.Center);
                if (c > 0)
                {
                    SoundEngine.PlaySound(SoundID.Item145.WithPitchOffset(-0.75f).WithVolumeScale(0.5f), pos);
                }
                else
                {
                    SoundEngine.PlaySound(SoundID.Item144.WithPitchOffset(-0.5f).WithVolumeScale(0.35f), pos);
                }
                Projectile P = Projectile.NewProjectileDirect(Projectile.GetSource_OnHit(target), pos, Vector2.Zero, ModContent.ProjectileType<TerraEcho>(), damage, 0, Projectile.owner, scale, c);
                P.localNPCImmunity[target.whoAmI] = -1;
            }
            ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.TerraBlade, new ParticleOrchestraSettings
            {
                PositionInWorld = target.Hitbox.ClosestPointInRect(Projectile.Center)
            }, default(int?));
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (Projectile.penetrate == Projectile.maxPenetrate)
            {
                Player player = Main.player[Projectile.owner];
                int damage = info.Damage;
                float scale = 1.35f * player.GetAdjustedItemScale(player.HeldItem);
                Vector2 pos = target.Hitbox.ClosestPointInRect(Projectile.Center);
                SoundEngine.PlaySound(SoundID.Item144.WithPitchOffset(-0.5f).WithVolumeScale(0.35f), pos);
                Projectile.NewProjectile(Projectile.GetSource_OnHit(target), pos, Vector2.Zero, ModContent.ProjectileType<TerraEcho>(), damage, 0, Projectile.owner, scale);

                ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.TerraBlade, new ParticleOrchestraSettings
                {
                    PositionInWorld = target.Hitbox.ClosestPointInRect(Projectile.Center)
                }, default(int?));
            }
        }

        // Copied from Terraria.Main.DrawProj_TerraBlade2()
        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 vector = Projectile.Center - Main.screenPosition;
            Asset<Texture2D> asset = TextureAssets.Projectile[Projectile.type];
            Rectangle rectangle = asset.Frame(1, 4, 0, 0, 0, 0);
            Vector2 vector2 = rectangle.Size() / 2f;
            float num = Projectile.scale * 1.1f;
            SpriteEffects spriteEffects = (Projectile.ai[0] < 0f) ? SpriteEffects.FlipVertically : 0;
            float num2 = Projectile.localAI[0] / Projectile.ai[1];
            float num3 = Utils.Remap(num2, 0f, 0.6f, 0f, 1f, true) * Utils.Remap(num2, 0.6f, 1f, 1f, 0f, true);
            float num4 = 0.975f;
            float num5 = Lighting.GetColor(Projectile.Center.ToTileCoordinates()).ToVector3().Length() / (float)Math.Sqrt(3.0);
            num5 = 0.5f + num5 * 0.5f;
            num5 = Utils.Remap(num5, 0.2f, 1f, 0f, 1f, true);
            Color color = new Color(45, 124, 205);
            Main.spriteBatch.Draw(asset.Value, vector, new Rectangle?(rectangle), color * num5 * num3, Projectile.rotation + Projectile.ai[0] * 0.7853982f * -1f * (1f - num2), vector2, num * 0.95f, spriteEffects, 0f);
            Color color2 = new Color(181, 230, 29);
            Color color3 = new Color(34, 177, 76);
            Color color4 = Color.White * num3 * 0.5f;
            color4.A = ((byte)((float)color4.A * (1f - num5)));
            Color color5 = color4 * num5 * 0.5f;
            color5.G = ((byte)((float)color5.G * num5));
            color5.B = ((byte)((float)color5.B * (0.25f + num5 * 0.75f)));
            Main.spriteBatch.Draw(asset.Value, vector, new Rectangle?(rectangle), color5 * 0.15f, Projectile.rotation + Projectile.ai[0] * 0.01f, vector2, num, spriteEffects, 0f);
            Main.spriteBatch.Draw(asset.Value, vector, new Rectangle?(rectangle), color3 * num5 * num3 * 0.3f, Projectile.rotation, vector2, num, spriteEffects, 0f);
            Main.spriteBatch.Draw(asset.Value, vector, new Rectangle?(rectangle), color2 * num5 * num3 * 0.5f, Projectile.rotation, vector2, num * num4, spriteEffects, 0f);
            Main.spriteBatch.Draw(asset.Value, vector, new Rectangle?(asset.Frame(1, 4, 0, 3, 0, 0)), Color.White * 0.6f * num3, Projectile.rotation + Projectile.ai[0] * 0.01f, vector2, num, spriteEffects, 0f);
            Main.spriteBatch.Draw(asset.Value, vector, new Rectangle?(asset.Frame(1, 4, 0, 3, 0, 0)), Color.White * 0.5f * num3, Projectile.rotation + Projectile.ai[0] * -0.05f, vector2, num * 0.8f, spriteEffects, 0f);
            Main.spriteBatch.Draw(asset.Value, vector, new Rectangle?(asset.Frame(1, 4, 0, 3, 0, 0)), Color.White * 0.4f * num3, Projectile.rotation + Projectile.ai[0] * -0.1f, vector2, num * 0.6f, spriteEffects, 0f);
            for (float num6 = 0f; num6 < 12f; num6 += 1f)
            {
                float num7 = Projectile.rotation + Projectile.ai[0] * (num6 - 2f) * -6.28318548f * 0.025f + Utils.Remap(num2, 0f, 1f, 0f, 0.7853982f, true) * Projectile.ai[0];
                Vector2 drawpos = vector + num7.ToRotationVector2() * ((float)asset.Width() * 0.5f - 6f) * num;
                float num8 = num6 / 12f;
                JoostFunctions.DrawPrettyStarSparkle(Projectile.Opacity, 0, drawpos, new Color(255, 255, 255, 0) * num3 * num8, color3, num2, 0f, 0.5f, 0.5f, 1f, num7, new Vector2(0f, Utils.Remap(num2, 0f, 1f, 3f, 0f, true)) * num, Vector2.One * num);
            }
            Vector2 drawpos2 = vector + (Projectile.rotation + Utils.Remap(num2, 0f, 1f, 0f, 0.7853982f, true) * Projectile.ai[0]).ToRotationVector2() * ((float)asset.Width() * 0.5f - 4f) * num;
            JoostFunctions.DrawPrettyStarSparkle(Projectile.Opacity, 0, drawpos2, new Color(255, 255, 255, 0) * num3 * 0.5f, color3, num2, 0f, 0.5f, 0.5f, 1f, 0f, new Vector2(2f, Utils.Remap(num2, 0f, 1f, 4f, 1f, true)) * num, Vector2.One * num * 1.5f);
            return false;
        }
    }
}


