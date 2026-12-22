using BTD_Mod_Helper.Api.Towers;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Behaviors.Abilities.Behaviors;
using Il2CppAssets.Scripts.Models.Towers.Behaviors.Attack;
using Il2CppAssets.Scripts.Models.Towers.Behaviors.Emissions;
using Il2CppAssets.Scripts.Models.Towers.Projectiles;
using Il2CppAssets.Scripts.Models.Towers.Projectiles.Behaviors;
using Il2CppAssets.Scripts.Models.Towers.Weapons;
using Il2CppAssets.Scripts.Models.TowerSets;
using Il2CppAssets.Scripts.Unity;

namespace TrickMonkeyMod
{
    internal class TrickMonkey : ModTower
    {
        public override int Cost => 600;

        public override TowerSet TowerSet => TowerSet.Primary;

        public override string BaseTower => TowerType.DartMonkey;

        public override string Description => "A monkey that uses a Yoyo to attack and stun the bloons. Yoyo bounces from bloon to bloon.";

        public override int TopPathUpgrades => 1;

        public override void ModifyBaseTowerModel(TowerModel towerModel)
        {
            AttackModel attackModel = towerModel.GetAttackModel();
            attackModel.name = "YoyoAttackModel";
            WeaponModel weaponModel = attackModel.weapons[0];
            weaponModel.name = "YoyoWeaponModel";
            weaponModel.emission.name = "YoyoEmissionModel";
            ProjectileModel projectileModel = weaponModel.projectile;
            projectileModel.name = "YoyoProjectile";
            projectileModel.id = "YoyoProjectile";

            projectileModel.display = Game.instance.model.GetTower("DartMonkey", 4, 0, 0).GetWeapon().projectile.display;

            projectileModel.GetBehavior<TravelStraitModel>().speed = 50f;
            //projectileModel.GetBehavior<TravelStraitModel>().speed = 20f;
            projectileModel.GetBehavior<TravelStraitModel>().lifespan = 4f;
            //projectileModel.GetBehavior<TravelStraitModel>().lifespan = 200f;

            projectileModel.AddBehavior(Game.instance.model.GetTower("MonkeyBuccaneer", 0, 4, 0).GetDescendant<ActivateAttackModel>().attacks[0].weapons[0].projectile.GetBehavior<CreateRopeEffectModel>().Duplicate());

            // --- RETURN PROJECTILE (yoyo returning to the monkey)

            // NOTE: The return logic continues in HarmonyPatches.cs

            ProjectileModel returnProjectile = projectileModel.Duplicate();

            returnProjectile.name = "YoyoReturnProjectile";

            returnProjectile.RemoveBehavior<DamageModel>();
            returnProjectile.pierce = 99999;

            returnProjectile.RemoveBehavior<TravelStraitModel>();

            returnProjectile.AddBehavior(new FollowPathModel("TravelPathYoyoReturnModel", 60, null, null, true));

            projectileModel.AddBehavior(new CreateProjectileOnExhaustFractionModel("CreateReturnProjectileModel", returnProjectile,
                new SingleEmissionModel("YoyoReturnEmissionModel", null),
                1, -1, false, false, false));

            // --- RICOCHET

            projectileModel.pierce = 3;
            projectileModel.AddBehavior(new RetargetOnContactModel("YoyoRetargetOnContact", 40, 0, 99999, TargetType.Close, 0.04f, true));

            // --- STUN

            SlowModel stun = Game.instance.model.GetTower("BombShooter", 4, 0, 0).GetDescendant<SlowModel>().Duplicate();
            stun.lifespan = 1f;
            stun.name = "YoyoStunSlowModel";
            projectileModel.AddBehavior(stun);

            SlowModifierForTagModel stunMod = Game.instance.model.GetTower("BombShooter", 4, 0, 0).GetDescendant<SlowModifierForTagModel>().Duplicate();
            projectileModel.AddBehavior(stunMod);

            // --- OTHER STATS

            towerModel.range = 30f;
            attackModel.range = towerModel.range;
            weaponModel.rate = 1.3f;

            towerModel.AddBehavior(new AttackModel("YoyoLimiterModel", null, 0, null, null, 0, 0, 0, false, false, 999, false, 0, false, false, true)
            {
                // im using this attack to determine the Yoyo limit. bad way to do this but whatever
                framesBeforeRetarget = 1
            });
        }
    }
}
