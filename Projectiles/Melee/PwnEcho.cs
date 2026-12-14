using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.ID;

namespace JoostMod.Projectiles.Melee
{
    public class PwnEcho : HammerEcho
    {
        public override string Texture => "JoostMod/Projectiles/Melee/HammerEcho";

        public override void SetDefaults()
        {
            Projectile.width = 284;
            Projectile.height = 284;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.timeLeft = maxTime;
            Projectile.tileCollide = false;
            Projectile.ArmorPenetration = 30;
            //Projectile.usesOwnerMeleeHitCD = true;
            critSizeScale = 1.65f;
            dustId = DustID.HallowedTorch;
            echoColor = new Color(255, 94, 179);
        }

    }
}

