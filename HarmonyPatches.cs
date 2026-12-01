using BTD_Mod_Helper;
using HarmonyLib;
using Il2CppAssets.Scripts;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Projectiles;
using Il2CppAssets.Scripts.Simulation.SMath;
using Il2CppAssets.Scripts.Simulation.Towers;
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
                //ModHelper.Msg<TrickMonkeyMod>("yo!");
                //ModHelper.Msg<TrickMonkeyMod>(__instance.model.name);
                //ModHelper.Msg<TrickMonkeyMod>(created.ToString());
                //ModHelper.Msg<TrickMonkeyMod>(owner.model.name);

                foreach (Projectile projectile in created)
                {
                    if (owner != null)
                    {
                        //ModHelper.Msg<TrickMonkeyMod>(projectile.model.name);
                        projectile.EmittedBy = owner;
                        projectile.emittedFrom = owner.Position;
                        Vector3 pathStart = new Vector3(0, owner.Position.Distance(projectile.Position));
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
}
