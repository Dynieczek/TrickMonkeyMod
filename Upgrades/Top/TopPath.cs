using BTD_Mod_Helper.Api.Towers;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Projectiles.Behaviors;
using Il2CppAssets.Scripts.Models.Towers.Weapons;
using Il2CppAssets.Scripts.Unity.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrickMonkeyMod.Upgrades.Top
{
    internal class BetterString : ModUpgrade<TrickMonkey>
    {
        public override int Path => TOP;
        public override int Tier => 1;

        public override int Cost => 320;

        public override string Description => "More durable string allows the Yoyo to travel faster. Increased attack speed for all other weapons.";

        public override int Priority => -1;

        public override void ApplyUpgrade(TowerModel towerModel)
        {
            towerModel.GetWeapon().projectile.GetBehavior<TravelStraitModel>().speed *= 1.6f;
            towerModel.GetWeapon().projectile.GetBehavior<CreateProjectileOnExhaustFractionModel>().projectile.GetBehavior<FollowPathModel>().speed *= 1.6f;

            foreach (WeaponModel w in towerModel.GetWeapons())
            {
                w.rate *= 0.8f;
            }
        }
    }
}
