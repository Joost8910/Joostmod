using JoostMod.Buffs;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;

namespace JoostMod.Projectiles.Melee
{
    public class PwnNail : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("True Pwnhammer");
            //ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5;
            //ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }
        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.aiStyle = -1; // ProjAIStyleID.StickProjectile;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 900;
            Projectile.alpha = 75;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = 18;
            height = 18;
            return base.TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.ai[2] < 0) // Struck by Hammer
            {
                Projectile.ai[0] = 2;
                Projectile.velocity = oldVelocity;
                return false;
            }
            return true;
        }
        public override void AI()
        {
            if (Projectile.timeLeft % 5 == 0)
            {
                int num1 = Dust.NewDust(
                         Projectile.position,
                         Projectile.width,
                         Projectile.height,
                         DustID.PortalBoltTrail, //Dust ID
                         -Projectile.velocity.X,
                         -Projectile.velocity.Y,
                         100, //alpha goes from 0 to 255
                         new Color(231, 135, 223),
                         1f
                         );

                Main.dust[num1].noGravity = true;
                Main.dust[num1].velocity *= 0.2f;
            }
            Lighting.AddLight(Projectile.Center, new Vector3(1f, 0.44f, 0.95f) * 0.5f);
            if (Projectile.ai[0] == 0) //Not yet struck target
            {
                if (Projectile.ai[2] >= 0) // Just Thrown
                {
                    Projectile.ai[2]++;
                    if (Projectile.ai[2] < 150)
                    {
                        Projectile.velocity *= 0.9f;
                        float rotSpeed = 0.8f;
                        if (Projectile.ai[2] >= 120)
                        {
                            rotSpeed *= (150 - Projectile.ai[2]) / 30; // Slow rotation as it ends
                        }
                        Projectile.rotation = MathHelper.WrapAngle(Projectile.rotation + MathHelper.PiOver4 * rotSpeed * Projectile.direction);
                    }
                    else if (Projectile.velocity.Y < 10)
                    {
                        Projectile.velocity.Y += 0.3f;
                        Projectile.rotation = MathHelper.Lerp(Projectile.rotation, Projectile.velocity.ToRotation() + MathHelper.PiOver4, 0.5f);
                    }
                }
                else // Struck by Hammer
                {
                    Projectile.ai[2]--;
                    if (Projectile.ai[2] <= -30)
                    {
                        Projectile.velocity.X *= 0.985f;
                        if (Projectile.velocity.Y < 10)
                        {
                            Projectile.velocity.Y += 0.3f;
                        }
                    }
                    Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
                }
            }
            if (Projectile.ai[0] == 1) //Struck Target
            {
                int npcIndex = (int)Projectile.ai[1];
                Projectile.ignoreWater = true;
                Projectile.tileCollide = false;
                if (npcIndex < 0 || npcIndex >= Main.maxNPCs)
                {
                    Projectile.Kill();
                }
                else 
                {
                    NPC target = Main.npc[npcIndex];
                    if (target.active && ! target.dontTakeDamage)
                    {
                        Projectile.Center = target.Center - Projectile.velocity;
                        Projectile.position.X += Projectile.localAI[0];
                        Projectile.position.Y += Projectile.localAI[1];
                        Projectile.gfxOffY = target.gfxOffY;
                        Projectile.localAI[2]++;
                        if (Projectile.localAI[2] % 30 == 0)
                        {
                            target.HitEffect(0, 1.0);
                        }
                        Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
                    }
                    else
                    {
                        Projectile.Kill();
                    }
                }
            }
            if (Projectile.ai[0] == 2) // Stuck Tile
            {
                Projectile.velocity = Vector2.Zero;
                Projectile.ai[2] = 1;
                Projectile.penetrate = 1;
            }
        }
        public override void OnKill(int timeLeft)
        {
            int num = Main.rand.Next(2, 6);
            for (int i = 0; i < num; i++)
            {
                Dust.NewDust(
                         Projectile.position,
                         Projectile.width,
                         Projectile.height,
                         DustID.PortalBoltTrail, //Dust ID
                         0,
                         0,
                         100, //alpha goes from 0 to 255
                         new Color(231, 135, 223),
                         1f
                         );
            }
            SoundEngine.PlaySound(SoundID.Item27, Projectile.Center);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.ai[0] == 0)
            {
                int nailNum = 1;
                int leastTimeLeft = 600;
                int earliestNail = Projectile.whoAmI;
                foreach (Projectile p in Main.ActiveProjectiles)
                {
                    if (p.active && p.type == Projectile.type && p.ai[0] == 1f && p.ai[1] == target.whoAmI)
                    {
                        nailNum++;
                        if (p.timeLeft < leastTimeLeft)
                        {
                            leastTimeLeft = p.timeLeft;
                            earliestNail = p.whoAmI;
                        }
                    }
                }
                if (nailNum > 10)
                {
                    Main.projectile[earliestNail].Kill();
                }
                Projectile.ai[0] = 1;
                Projectile.ai[1] = target.whoAmI;
                Projectile.timeLeft = 600;
                target.AddBuff(ModContent.BuffType<Nailed>(), 600);
                Projectile.localAI[0] = Projectile.Center.X - target.Center.X;
                Projectile.localAI[1] = Projectile.Center.Y - target.Center.Y;

            }
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Projectile.ai[2] >= 0)
            {
                if (Projectile.ai[0] == 0) //Not Struck
                {
                    modifiers.FinalDamage *= 0.5f;
                    modifiers.Knockback *= 0.5f;
                }
                if (Projectile.ai[0] == 2) //In Tile
                {
                    modifiers.Knockback *= 0.25f;
                }
                modifiers.HitDirectionOverride = Math.Sign(target.Center.X - Projectile.Center.X);
            }
        }
        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            if (Projectile.ai[2] >= 0)
            {
                if (Projectile.ai[0] == 0) //Not Struck
                {
                    modifiers.FinalDamage *= 0.5f;
                    modifiers.Knockback *= 0.5f;
                }
                if (Projectile.ai[0] == 2) //In Tile
                {
                    modifiers.Knockback *= 0.25f;
                }
                modifiers.HitDirectionOverride = Math.Sign(target.Center.X - Projectile.Center.X);
            }
        }
        public override bool? CanDamage()
        {
            if (Projectile.ai[0] == 1)
            {
                return false;
            }
            return base.CanDamage();
        }
    }
}

