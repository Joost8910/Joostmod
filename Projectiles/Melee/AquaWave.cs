using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace JoostMod.Projectiles.Melee
{
    public class AquaWave : ModProjectile
    {
        private ref float IsCrit => ref Projectile.ai[0];
        private ref float Dir => ref Projectile.ai[1];
        private ref float WaveCheck => ref Projectile.ai[2];
        private ref float FrameFreq => ref Projectile.localAI[0];
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("True Blood Breaker");
            Main.projFrames[Type] = 13;
        }
        public override void SetDefaults()
        {
            Projectile.width = 44;
            Projectile.height = 44;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 15;
            Projectile.timeLeft = 150;
            Projectile.tileCollide = true;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (WaveCheck == 1)
            {
                WaveCheck = 2;
                Projectile.timeLeft = (int)FrameFreq * 13;
            }
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            /*if (Projectile.damage > 1)
            {
                Projectile.damage--;
            }*/
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            /*if (Projectile.damage > 1)
            {
                Projectile.damage--;
            }*/
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (IsCrit > 0)
            {
                modifiers.SetCrit();
            }
            else
            {
                modifiers.DisableCrit();
            }
        }
        public override void ModifyDamageHitbox(ref Rectangle hitbox)
        {
            if (WaveCheck >= 2)
            {
                switch (Projectile.frame)
                {
                    case 0:
                        hitbox.Width = 82;
                        hitbox.Height = 4;
                        break;
                    case 1:
                        hitbox.Width = 80;
                        hitbox.Height = 18;
                        break;
                    case 2:
                        hitbox.Width = 76;
                        hitbox.Height = 32;
                        break;
                    case 3:
                    case 4:
                    case 5:
                    case 6:
                        hitbox.Width = 68;
                        hitbox.Height = 46;
                        break;
                    case 7:
                        hitbox.Width = 92;
                        hitbox.Height = 42;
                        break;
                    case 8:
                        hitbox.Width = 112;
                        hitbox.Height = 36;
                        break;
                    case 9:
                        hitbox.Width = 112;
                        hitbox.Height = 32;
                        break;
                    case 10:
                        hitbox.Width = 112;
                        hitbox.Height = 22;
                        break;
                    case 11:
                        hitbox.Width = 112;
                        hitbox.Height = 16;
                        break;
                    default:
                        hitbox.Width = 112;
                        hitbox.Height = 6;
                        break;
                }
                hitbox.Width = (int)(hitbox.Width * Projectile.scale);
                hitbox.Height = (int)(hitbox.Height * Projectile.scale);
                hitbox.Y = (int)Projectile.position.Y + (Projectile.height - hitbox.Height);
                int maxWidth = (int)(112 * Projectile.scale);
                int bonusWidth = (int)(10 * Projectile.scale);
                if (Dir > 0)
                {
                    hitbox.X = (int)Projectile.position.X + (Projectile.width - maxWidth) / 2;
                }
                else
                {
                    hitbox.X = (int)Projectile.position.X + (maxWidth + bonusWidth - hitbox.Width - Projectile.width);
                }
            }
                
        }
        public override void AI()
        {
            Projectile.direction = (int)Dir;
            Projectile.spriteDirection = Projectile.direction;
            if (WaveCheck == 0)
            {
                if (IsCrit > 0)
                {
                    Projectile.scale = 1.5f;
                    FrameFreq = 5;
                }
                else
                {
                    FrameFreq = 4;
                }
                Projectile.Resize((int)(Projectile.width * Projectile.scale), (int)(Projectile.height * Projectile.scale));
                WaveCheck++;
            }
            if (WaveCheck == 1) // Ball
            {
                if (Projectile.velocity.Y < 10)
                {
                    Projectile.velocity.Y += 0.3f;
                }
                Projectile.rotation += Projectile.direction * MathHelper.ToRadians(11);
            }
            else // Wave
            {
                Projectile.rotation = 0;
                WaveCheck++;
                if (WaveCheck % FrameFreq == 0)
                {
                    Projectile.frame++;
                    if (Projectile.frame == Main.projFrames[Type] - 2)
                    {
                        Projectile.timeLeft = (int)FrameFreq * 2;
                    }
                    if (Projectile.frame >= Main.projFrames[Type])
                    {
                        Projectile.Kill();
                    }
                }
                if (Projectile.timeLeft <= FrameFreq * 3)
                {
                    Projectile.velocity.X *= 0.8f;
                    Projectile.damage = (int)(Projectile.damage * 0.9f);
                }
                else
                {
                    Projectile.velocity.X = 3 * Projectile.direction;
                }
                float s = 0.5f;
                Collision.StepUp(ref Projectile.position, ref Projectile.velocity, Projectile.width, Projectile.height, ref s, ref Projectile.gfxOffY, 1, false, 0);
                if (Projectile.velocity.Y < 6)
                {
                    Projectile.velocity.Y += 0.2f;
                }
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects effects = SpriteEffects.None;
            if (Projectile.spriteDirection < 0)
            {
                effects = SpriteEffects.FlipHorizontally;
            }

            float scale = Projectile.scale;//(MaxScale / maxTime) * (maxTime - Projectile.timeLeft);
            if (WaveCheck <= 11)
            {
                Color ballColor = lightColor;
                ballColor *= (11f - WaveCheck) / 10;
                Texture2D ballTex = ModContent.Request<Texture2D>($"{Texture}_Ball").Value;
                Vector2 ballOffset = new Vector2(0, (WaveCheck - 1) * 4);
                Vector2 ballOrigin = new Vector2(ballTex.Width / 2, ballTex.Height / 2);
                Rectangle? ballRect = new Rectangle?(new Rectangle(0, 0, ballTex.Width, ballTex.Height - (int)(ballOffset.Y)));
                Main.EntitySpriteDraw(ballTex, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY) + ballOffset, ballRect, ballColor, Projectile.rotation, ballOrigin, scale, effects);
            }
            if (WaveCheck > 1)
            {
                Color color = lightColor;

                if (Projectile.timeLeft < FrameFreq * 2)
                {
                    color *= Projectile.timeLeft / (FrameFreq * 2f);
                }
                Texture2D tex = TextureAssets.Projectile[Projectile.type].Value;
                int frameHeight = tex.Height / Main.projFrames[Type];
                Vector2 drawOrigin = new Vector2(tex.Width / 2, frameHeight / 2);
                Vector2 drawPos = Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY);
                Rectangle? drawRect = new Rectangle?(new Rectangle(0, Projectile.frame * frameHeight, tex.Width, frameHeight));
                Main.EntitySpriteDraw(tex, drawPos, drawRect, color, 0, drawOrigin, scale, effects);
            }
            return false;
        }
    }
}
