using BTD_Mod_Helper;
using BTD_Mod_Helper.Api.Towers;
using BTD_Mod_Helper.Extensions;
using HarmonyLib;
using Il2CppAssets.Scripts.Models;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Behaviors.Abilities.Behaviors;
using Il2CppAssets.Scripts.Models.Towers.Behaviors.Attack;
using Il2CppAssets.Scripts.Models.Towers.Behaviors.Emissions;
using Il2CppAssets.Scripts.Models.Towers.Projectiles;
using Il2CppAssets.Scripts.Models.Towers.Projectiles.Behaviors;
using Il2CppAssets.Scripts.Models.Towers.Weapons;
using Il2CppAssets.Scripts.Models.TowerSets;
using Il2CppAssets.Scripts.Simulation;
using Il2CppAssets.Scripts.Simulation.Towers;
using Il2CppAssets.Scripts.Simulation.Towers.Projectiles.Behaviors;
using Il2CppAssets.Scripts.Unity;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine.Assertions;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Linq.Expressions.Interpreter;

namespace TrickMonkeyMod
{
    internal class TrickMonkey : ModTower
    {
        public override int Cost => 400;

        public override TowerSet TowerSet => TowerSet.Primary;

        public override string BaseTower => TowerType.DartMonkey;

        public override string Description => "A monkey that uses a YoYo to attack and stun the bloons. YoYo bounces from bloon to bloon.";

        public override void ModifyBaseTowerModel(TowerModel towerModel)
        {
            AttackModel attackModel = towerModel.GetAttackModel();
            WeaponModel weaponModel = attackModel.weapons[0];
            weaponModel.name = "YoyoAttackModel";
            ProjectileModel projectileModel = weaponModel.projectile;
            projectileModel.name = "YoYoProjectile";
            projectileModel.id = "YoYoProjectile";

            projectileModel.display = Game.instance.model.GetTower("DartMonkey", 4, 0, 0).GetWeapon().projectile.display;

            projectileModel.GetBehavior<TravelStraitModel>().speed = 150f;
            projectileModel.GetBehavior<TravelStraitModel>().lifespan = 6f;

            // --- RETURN PROJECTILE (yoyo returning to the monkey)

            // NOTE: The return logic continues in HarmonyPatches.cs

            ProjectileModel returnProjectile = projectileModel.Duplicate();

            returnProjectile.name = "YoYoReturnProjectile";

            returnProjectile.RemoveBehavior<DamageModel>();
            returnProjectile.pierce = 99999;

            returnProjectile.RemoveBehavior<TravelStraitModel>();

            returnProjectile.AddBehavior(new FollowPathModel("TravelPathYoYoModel", 200, null, null, true));

            projectileModel.AddBehavior(new CreateProjectileOnExhaustFractionModel("CreateReturnProjectileModel", returnProjectile,
                new SingleEmissionModel("ReturnEmissionModel", null),
                1, -1, false, false, false));

            // --- RICOCHET

            projectileModel.pierce = 3;
            projectileModel.AddBehavior(new RetargetOnContactModel("YoYoRetargetOnContact", 40, 0, 99999, TargetType.Close, 0.04f, true));

            // --- STUN

            SlowModel stun = Game.instance.model.GetTower("BombShooter", 4, 0, 0).GetDescendant<SlowModel>().Duplicate();
            stun.lifespan = 0.2f;
            stun.name = "YoYoStunSlowModel";
            projectileModel.AddBehavior(stun);

            // --- OTHER STATS

            towerModel.range = 30f;
            attackModel.range = towerModel.range;
            weaponModel.rate = 3f;
        }
    }

    /*[HarmonyPatch(typeof(Il2CppAssets.Scripts.Simulation.Towers.Projectiles.Projectile), nameof(Il2CppAssets.Scripts.Simulation.Towers.Projectiles.Projectile.CollideBloon))]
    public static class ProjectileExhaustPatch
    {
        public static void Prefix(Il2CppAssets.Scripts.Simulation.Towers.Projectiles.Projectile __instance)
        {
            ModHelper.Msg<TrickMonkeyMod>(__instance.model.name);
            if (__instance.model.name.Contains("YoYoProjectile"))
            {
                __instance.projectileModel.scale *= 2;
                __instance.projectileModel.pierce = 2f;
                //__instance.isDestroyed = false;
            }
        }
    }*/

    // TODO: MAKE HARMONY PATCH OF THE FUCKING MOTHERFUCKING CREATE PROJECTILE ON EXHAUST FRACTION YOU GOT THIS PLEASEEEE TELL ME ITS POSSIBLE


    /*[HarmonyPatch(typeof(Tower), nameof(Tower.OnProjectilesCreated))]
    internal class ProjCreatedPatch
    {
        public static void Prefix(Tower __instance, List<Il2CppAssets.Scripts.Simulation.Towers.Projectiles.Projectile> projectiles)
        {
            ModHelper.Msg<TrickMonkeyMod>(__instance.Id);
            ModHelper.Msg<TrickMonkeyMod>(projectiles.ToString());
        }
    }*/
}
