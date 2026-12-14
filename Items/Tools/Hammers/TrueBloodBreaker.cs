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
    public class TrueBloodBreaker : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("True Blood Breaker");
        }
        public override void SetDefaults()
        {
            Item.damage = 108;
            Item.DamageType = DamageClass.Melee/* tModPorter Suggestion: Consider MeleeNoSpeed for no attack speed scaling */;
            Item.width = 84;
            Item.height = 80;
            Item.useTime = 13;
            Item.useAnimation = 39;
            Item.knockBack = 9;
            Item.value = 500000;
            Item.rare = ItemRarityID.Yellow;
            Item.UseSound = SoundID.Item1;
            Item.hammer = 90;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.tileBoost = 2;
            Item.autoReuse = true;
            Item.useTurn = false;
            Item.noMelee = true;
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
        }
        public override bool? UseItem(Player player)/* tModPorter Suggestion: Return null instead of false */
        {
            if (player.ItemAnimationJustStarted)
            {
                player.ChangeDir(Math.Sign(Main.MouseWorld.X - player.Center.X));
                /*if (player.controlDown)
                {
                    Vector2 vel = new Vector2(3f * player.direction, 0f);
                    Vector2 pos = new Vector2(player.Center.X + 64 * player.direction * Item.scale, player.Center.Y - 40 * player.gravDir);
                    int type = ModContent.ProjectileType<NightWave>();
                    int damage = player.GetWeaponDamage(Item);
                    float kb = player.GetWeaponKnockback(Item);
                    SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, player.Center);
                    Projectile.NewProjectile(player.GetSource_ItemUse(Item), pos, vel, type, damage, kb, player.whoAmI, player.gravDir);

                    Item.noMelee = true;
                    Item.noUseGraphic = true;
                    //Item.useStyle = ItemUseStyleID.HoldUp;
                    player.itemAnimation = (int)(player.itemAnimationMax * 2.5f);
                    return true;
                }
                else
                {*/
                //Item.useStyle = ItemUseStyleID.Swing;

                Vector2 vel = new Vector2(player.direction, 0);
                int type = ModContent.ProjectileType<TrueBloodSwing>();
                int damage = player.GetWeaponDamage(Item);
                float kb = player.GetWeaponKnockback(Item);
                float scale = player.GetAdjustedItemScale(Item) * 1.4f;
                Projectile.NewProjectile(player.GetSource_ItemUse(Item), player.MountedCenter, vel, type, damage, kb, player.whoAmI, player.direction * player.gravDir, player.itemAnimationMax, scale);

                return true;
                //}
            }
            return true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<BloodBreaker>()
                .AddIngredient(ItemID.SoulofMight, 20)
                .AddIngredient(ItemID.SoulofSight, 20)
                .AddIngredient(ItemID.SoulofFright, 20)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
    public class TrueBloodSwing : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_983";
        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.TrueExcalibur);
            //AIType = ProjectileID.NightsEdge;
        }
        public override void AI()
        {
            float num9 = Projectile.rotation + Main.rand.NextFloatDirection() * 1.57079637f * 0.7f;
            Vector2 position2 = Projectile.Center + num9.ToRotationVector2() * 84f * Projectile.scale;
            Vector2 vector = (num9 + Projectile.ai[0] * 1.57079637f).ToRotationVector2();
            if (Main.rand.NextFloat() * 2f < Projectile.Opacity)
            {
                Dust expr_3FE = Dust.NewDustPerfect(Projectile.Center + num9.ToRotationVector2() * (Main.rand.NextFloat() * 80f * Projectile.scale + 20f * Projectile.scale), DustID.FireworksRGB, new Vector2?(vector * 1f), 100, Color.Lerp(Color.Gold, Color.White, Main.rand.NextFloat() * 0.3f), 0.4f);
                expr_3FE.fadeIn = 0.4f + Main.rand.NextFloat() * 0.15f;
                expr_3FE.noGravity = true;
            }
            if (Main.rand.NextFloat() * 1.5f < Projectile.Opacity)
            {
                Dust.NewDustPerfect(position2, DustID.TintableDustLighted, new Vector2?(vector * 1f), 100, Color.Goldenrod * Projectile.Opacity, 1.2f * Projectile.Opacity);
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
                Projectile P = Projectile.NewProjectileDirect(Projectile.GetSource_OnHit(target), pos, Vector2.Zero, ModContent.ProjectileType<TrueBloodEcho>(), damage, 0, Projectile.owner, scale, c);
                P.localNPCImmunity[target.whoAmI] = -1;
            }
            /*ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.TrueNightsEdge, new ParticleOrchestraSettings
            {
                PositionInWorld = target.Hitbox.ClosestPointInRect(Projectile.Center)
            }, default(int?));*/
            for (int i = 0; i < 4; i++)
            {
                Dust.NewDustDirect(target.Hitbox.ClosestPointInRect(Projectile.Center), 0, 0, DustID.RedTorch).noGravity = true;
                float rot = MathHelper.ToRadians(i * (360f / 4) + 45f);
                Dust.NewDustPerfect(target.Hitbox.ClosestPointInRect(Projectile.Center), DustID.PortalBoltTrail, rot.ToRotationVector2() * 1, 0, Color.OrangeRed, 2f).noGravity = true;
                Dust.NewDustPerfect(target.Hitbox.ClosestPointInRect(Projectile.Center), DustID.PortalBoltTrail, rot.ToRotationVector2() * 2, 0, Color.Orange, 2f).noGravity = true;
                Dust.NewDustPerfect(target.Hitbox.ClosestPointInRect(Projectile.Center), DustID.PortalBoltTrail, rot.ToRotationVector2() * 3, 0, Color.Gold, 2f).noGravity = true;
            }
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
                Projectile.NewProjectile(Projectile.GetSource_OnHit(target), pos, Vector2.Zero, ModContent.ProjectileType<TrueBloodEcho>(), damage, 0, Projectile.owner, scale);

                /*ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.TrueNightsEdge, new ParticleOrchestraSettings
                {
                    PositionInWorld = target.Hitbox.ClosestPointInRect(Projectile.Center)
                }, default(int?));*/
                for (int i = 0; i < 4; i++)
                {
                    Dust.NewDustDirect(target.Hitbox.ClosestPointInRect(Projectile.Center), 0, 0, DustID.RedTorch).noGravity = true;
                    float rot = MathHelper.ToRadians(i * (360f / 4) + 45f);
                    Dust.NewDustPerfect(target.Hitbox.ClosestPointInRect(Projectile.Center), DustID.PortalBoltTrail, rot.ToRotationVector2() * 1, 0, Color.OrangeRed, 2f).noGravity = true;
                    Dust.NewDustPerfect(target.Hitbox.ClosestPointInRect(Projectile.Center), DustID.PortalBoltTrail, rot.ToRotationVector2() * 2, 0, Color.Orange, 2f).noGravity = true;
                    Dust.NewDustPerfect(target.Hitbox.ClosestPointInRect(Projectile.Center), DustID.PortalBoltTrail, rot.ToRotationVector2() * 3, 0, Color.Gold, 2f).noGravity = true;
                }
            }
        }

        // Copied from Terraria.Main.DrawProj_NightsEdge()
        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 vector = Projectile.Center - Main.screenPosition;
            Asset<Texture2D> asset = TextureAssets.Projectile[Projectile.type];
            Rectangle rectangle = asset.Frame(1, 4, 0, 0, 0, 0);
            Vector2 vector2 = rectangle.Size() / 2f;
            float num = Projectile.scale * 1.1f;
            SpriteEffects spriteEffects = (Projectile.ai[0] < 0f) ? SpriteEffects.FlipVertically : SpriteEffects.None;
            float num2 = Projectile.localAI[0] / Projectile.ai[1];
            float num3 = Utils.Remap(num2, 0f, 0.6f, 0f, 1f, true) * Utils.Remap(num2, 0.6f, 1f, 1f, 0f, true);
            float num4 = 0.975f;
            float num5 = num3;
            float num6 = Lighting.GetColor(Projectile.Center.ToTileCoordinates()).ToVector3().Length() / (float)Math.Sqrt(3.0);
            num6 = Utils.Remap(num6, 0.2f, 1f, 0f, 1f, true);
            Color color = Color.Lerp(new Color(60, 20, 20, 120), new Color(160, 100, 50, 120), num5);
            Main.spriteBatch.Draw(asset.Value, vector, new Rectangle?(rectangle), color * num6 * num3, Projectile.rotation + Projectile.ai[0] * 0.7853982f * -1f * (1f - num2), vector2, num, spriteEffects, 0f);
            Color color2 = Color.Lerp(new Color(180, 40, 40), new Color(253, 152, 0), num5);
            Color color3 = Color.Lerp(new Color(255, 255, 40), new Color(255, 246, 120), num5);
            Color color4 = Color.White * num3 * 0.5f;
            color4.A = ((byte)((float)color4.A * (1f - num6)));
            Color color5 = color4 * num6 * 0.5f;
            color5.G = ((byte)((float)color5.G * num6));
            color5.B = ((byte)((float)color5.R * (0.25f + num6 * 0.75f)));
            Main.spriteBatch.Draw(asset.Value, vector, new Rectangle?(rectangle), color5 * 0.15f, Projectile.rotation + Projectile.ai[0] * 0.01f, vector2, num, spriteEffects, 0f);
            Main.spriteBatch.Draw(asset.Value, vector, new Rectangle?(rectangle), color3 * num6 * num3 * 0.3f, Projectile.rotation, vector2, num, spriteEffects, 0f);
            Main.spriteBatch.Draw(asset.Value, vector, new Rectangle?(rectangle), color2 * num6 * num3 * 0.5f, Projectile.rotation, vector2, num * num4, spriteEffects, 0f);
            Main.spriteBatch.Draw(asset.Value, vector, new Rectangle?(asset.Frame(1, 4, 0, 3, 0, 0)), Color.White * 0.6f * num3, Projectile.rotation + Projectile.ai[0] * 0.01f, vector2, num, spriteEffects, 0f);
            Main.spriteBatch.Draw(asset.Value, vector, new Rectangle?(asset.Frame(1, 4, 0, 3, 0, 0)), Color.White * 0.5f * num3, Projectile.rotation + Projectile.ai[0] * -0.05f, vector2, num * 0.8f, spriteEffects, 0f);
            Main.spriteBatch.Draw(asset.Value, vector, new Rectangle?(asset.Frame(1, 4, 0, 3, 0, 0)), Color.White * 0.4f * num3, Projectile.rotation + Projectile.ai[0] * -0.1f, vector2, num * 0.6f, spriteEffects, 0f);
            float num7 = num * 0.75f;
            for (float num8 = 0f; num8 < 12f; num8 += 1f)
            {
                float num9 = Projectile.rotation + Projectile.ai[0] * num8 * -6.28318548f * 0.025f + Utils.Remap(num2, 0f, 0.6f, 0f, 0.95504415f, true) * Projectile.ai[0];
                Vector2 drawpos = vector + num9.ToRotationVector2() * ((float)asset.Width() * 0.5f - 6f) * num;
                float num10 = num8 / 12f;
                JoostFunctions.DrawPrettyStarSparkle(Projectile.Opacity, 0, drawpos, new Color(255, 255, 255, 0) * num3 * num10, color3, num2, 0f, 0.5f, 0.5f, 1f, num9, new Vector2(0f, Utils.Remap(num2, 0f, 1f, 3f, 0f, true)) * num7, Vector2.One * num7);
            }
            Vector2 drawpos2 = vector + (Projectile.rotation + Utils.Remap(num2, 0f, 0.6f, 0f, 0.95504415f, true) * Projectile.ai[0]).ToRotationVector2() * ((float)asset.Width() * 0.5f - 4f) * num;
            JoostFunctions.DrawPrettyStarSparkle(Projectile.Opacity, 0, drawpos2, new Color(255, 255, 255, 0) * num3 * 0.5f, color3, num2, 0f, 0.5f, 0.5f, 1f, 0f, new Vector2(2f, Utils.Remap(num2, 0f, 1f, 4f, 1f, true)) * num7, Vector2.One * num7);

            return false;
        }
    }
}


