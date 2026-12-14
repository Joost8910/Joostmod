using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.ID;

namespace JoostMod.Projectiles.Melee
{
    public class TerraEcho : HammerEcho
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

            dustId = DustID.TerraBlade;
            echoColor = new Color(151, 255, 125);
            critSizeScale = 1.65f;
            recursionDamageScaling = 0.25f;
        }

    }
}

