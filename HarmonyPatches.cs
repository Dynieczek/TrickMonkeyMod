using BTD_Mod_Helper;
using HarmonyLib;
using Il2CppAssets.Scripts;
using Il2CppAssets.Scripts.Models.Towers.Projectiles;
using Il2CppAssets.Scripts.Simulation.SMath;
using Il2CppAssets.Scripts.Simulation.Towers;
using Il2CppAssets.Scripts.Simulation.Towers.Behaviors.Attack;
using Il2CppAssets.Scripts.Simulation.Towers.Emissions;
using Il2CppAssets.Scripts.Simulation.Towers.Projectiles;
using Il2CppAssets.Scripts.Simulation.Towers.Projectiles.Behaviors;
using Il2CppAssets.Scripts.Simulation.Towers.Weapons;
using Il2CppSystem.Collections.Generic;

namespace TrickMonkeyMod
{
    [HarmonyPatch(typeof(SingleEmission), nameof(SingleEmission.Emit))]
    internal class ReturnPatch
    {
        public static void Postfix(SingleEmission __instance, ProjectileModel projectileDef, Vector3 ejectPoint, Target target, int elapsed, Tower owner, Weapon weapon, List<Projectile> created, bool doubleShot, List<ObjectId> collidedWith)
        {
            if (__instance.model.name.Contains("ReturnEmissionModel"))
            {
                foreach (Projectile projectile in created)
                {
                    if (owner != null)
                    {
                        projectile.EmittedBy = owner;
                        projectile.emittedBy = owner;
                        projectile.emittedFrom = owner.Position;
                        //Vector2 diff = new Vector2(projectile.Position.Z, projectile.Position.X) - new Vector2(owner.Position.Z, owner.Position.X);
                        //diff.Rotate((float)owner.Rotation);
                        Vector3 pathStart = new Vector3(0, owner.Position.Distance(projectile.Position));

                        //Vector2 v = new Vector2(0, owner.Position.Distance(projectile.Position));

                        //float angleToProj = owner.Position.AngleBetween(projectile.Position);
                        //float angleDiff = (float)owner.Rotation - angleToProj;

                        //ModHelper.Msg<TrickMonkeyMod>("angleToProj: " + angleToProj);
                        //ModHelper.Msg<TrickMonkeyMod>("angleDiff: " + angleDiff);
                        //ModHelper.Msg<TrickMonkeyMod>("tower_rot: " + owner.Rotation);

                        //v.Rotate(-angleDiff);

                        //Vector3 pathStart = new Vector3(diff.x, diff.y);
                        //Vector3 pathStart = new Vector3(v.x, v.y);
                        Vector3 pathEnd = Vector3.zero;
                        projectile.GetProjectileBehavior<FollowPath>().SetPath((Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStructArray<Vector3>)(new Vector3[] { pathStart, pathEnd }));
                    }
                    else
                    {
                        projectile.Destroy();
                    }
                }
            }
        }
    }

    [HarmonyPatch(typeof(Tower), nameof(Tower.OnRoundComplete))]
    internal class YoyoWeaponAttackLimitRoundClearPatch
    {
        public static void Prefix(Tower __instance)
        {
            if (YoyoCounterEmitPatch.projectileCounter.ContainsKey(__instance))
            {
                YoyoCounterEmitPatch.projectileCounter[__instance].Clear();
                YoyoCounterEmitPatch.ToggleYoyoPause(__instance);
            }
        }
    }

    [HarmonyPatch(typeof(Weapon), nameof(Weapon.Emit))]
    internal class YoyoWeaponAttackPreventionPatch
    {
        public static bool Prefix(Weapon __instance, Tower owner)
        {
            if (YoyoCounterEmitPatch.projectileCounter.ContainsKey(owner)) {
                return YoyoCounterEmitPatch.projectileCounter[owner].Count < YoyoCounterEmitPatch.GetYoyoLimit(owner);
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(SingleEmission), nameof(SingleEmission.Emit))]
    internal class YoyoCounterEmitPatch
    {
        public static Dictionary<Tower, List<Projectile>> projectileCounter = new Dictionary<Tower, List<Projectile>>();

        public static void Postfix(SingleEmission __instance, Tower owner, List<Projectile> created)
        {
            if (owner == null) return;

            if (__instance.model.name.Contains("Yoyo"))
            {
                if (!projectileCounter.ContainsKey(owner))
                {
                    projectileCounter.Add(owner, new List<Projectile>());
                }

                foreach (Projectile p in created.Duplicate())
                {
                    projectileCounter[owner].Add(p);
                }

                ToggleYoyoPause(owner);
            }
        }

        public static void ToggleYoyoPause(Tower tower, bool invert = false)
        {
            bool pause = projectileCounter[tower].Count >= GetYoyoLimit(tower);
            if (invert) pause = !pause;
            Attack? attack = tower.GetTowerBehaviors<Attack>().Find(el => el.model.name.Contains("YoyoAttackModel"));
            if (attack != null)
            {
                tower.ToggleWeaponPaused(pause, attack.attackModel.weapons[0]);
            }
        }

        public static int GetYoyoLimit(Tower tower)
        {
            Attack? attack = tower.GetTowerBehaviors<Attack>().Find(el => el.model.name.Contains("YoyoLimiterModel"));

            if (attack != null)
            {
                return attack.attackModel.framesBeforeRetarget;
            }
            return 0;
        }
    }

    [HarmonyPatch(typeof(Projectile), nameof(Projectile.Exhausted))]
    internal class YoyoCounterDeathPatch
    {
        public static void Prefix(Projectile __instance)
        {
            Tower owner = __instance.emittedBy;

            if (owner == null) return;
            if (YoyoCounterEmitPatch.projectileCounter.ContainsKey(owner))
            {
                if (YoyoCounterEmitPatch.projectileCounter[owner].Contains(__instance))
                {
                    YoyoCounterEmitPatch.projectileCounter[owner].Remove(__instance);
                    YoyoCounterEmitPatch.ToggleYoyoPause(owner);
                }
            }
        }
    }
}
