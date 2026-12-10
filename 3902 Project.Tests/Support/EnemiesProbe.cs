using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Enemies;
using Enemies.Bosses;
using Enemies.Traps;
using Interfaces;
using Microsoft.Xna.Framework;
using Projectiles;
using Tests.Support.Probe;

namespace Tests.Support
{
    // What the enemy specs read about enemies and what they throw: where each one is, its hitbox, its health, and
    // whether it is flashing from a hit, hiding in the wall or holding Link. Kept out of the specs, so a refactor
    // that moves any of these only has to change this file
    internal static class EnemiesProbe
    {
        private const BindingFlags InstanceMembers = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        // The enemies Link can see right now: none while they are appearing (see Room.Enemies)
        public static IReadOnlyList<IEnemy> Enemies(this TestGame game) => game.Room.Enemies;

        public static IEnemy TheEnemy(this TestGame game) => game.Room.Enemies.Single();

        public static IEnemy[] EnemiesOfKind(this TestGame game, string kind) =>
            game.Room.Enemies.Where(enemy => Labels.Of(enemy) == kind).ToArray();

        public static bool IsInRoom(this TestGame game, IEnemy enemy) => game.Room.Enemies.Contains(enemy);

        // Its top-left corner. Every enemy has one, but each kind keeps its own (as in Probe/RoomSnapshot)
        public static Vector2 PositionOf(IEnemy enemy)
        {
            return enemy switch
            {
                WanderingEnemy wanderer => wanderer.Position,
                BladeTrap trap => trap.Position,
                Aquamentus boss => boss.Position,
                _ => throw new KeyNotFoundException($"The enemy probe doesn't know where a {Labels.Of(enemy)} is")
            };
        }

        // Empty while it has none (a Wallmaster in the wall)
        public static Rectangle HitboxOf(IEnemy enemy) => enemy.Collider?.GetCollider() ?? Rectangle.Empty;

        // null for an enemy that can't be hurt (the Blade Trap)
        public static int? HitPointsOf(IEnemy enemy) => PrivateReads.HitPoints(enemy);

        public static bool IsFlashing(IEnemy enemy) => enemy is IDamageable { IsInvincible: true };

        public static bool IsHidden(IEnemy enemy) => enemy is IHidingEnemy { IsHidden: true };

        public static bool IsHoldingLink(IEnemy enemy) => enemy is ILinkGrabber { IsHoldingLink: true };

        // How far from its position its picture is drawn this frame (WanderingEnemy's protected DrawOffset): the
        // only way to see a Gel shake, since nothing is drawn in the tests
        public static Vector2 PictureOffsetOf(IEnemy enemy)
        {
            PropertyInfo property = typeof(WanderingEnemy).GetProperty("DrawOffset", InstanceMembers)
                ?? throw new MissingMemberException("WanderingEnemy.DrawOffset");

            return (Vector2)property.GetValue(enemy);
        }

        // What the enemies have thrown or breathed: Goriyas' boomerangs and Aquamentus's fireballs
        public static IProjectile[] EnemyProjectiles(this TestGame game) =>
            game.Projectiles.Where(projectile => projectile.Owner == ProjectileOwner.Enemy).ToArray();

        // Link's weapons of one kind (by label, e.g. Arrow) still in the room
        public static int CountLinks(this TestGame game, string kind) =>
            game.Projectiles.Count(projectile => projectile.Owner == ProjectileOwner.Link && Labels.Of(projectile) == kind);

        public static Rectangle HitboxOf(IProjectile projectile) => projectile.Collider?.GetCollider() ?? Rectangle.Empty;

        // Link's boomerang's hitbox while it is out, or empty
        public static Rectangle LinksBoomerang(this TestGame game) =>
            game.Projectiles.Where(projectile => projectile.Owner == ProjectileOwner.Link)
                .Where(projectile => Labels.Of(projectile) == "Boomerang").Select(HitboxOf).FirstOrDefault();

        // The blast of a bomb going off, or empty while none is
        public static Rectangle Blast(this TestGame game) =>
            game.Projectiles.Where(projectile => projectile.IsBlast && projectile.Collider != null)
                .Select(HitboxOf).FirstOrDefault();

        // The labels of the items lying in the room, in the room's order
        public static string[] ItemsLying(this TestGame game) => game.Room.Items.Select(Labels.Of).ToArray();

        public static Rectangle[] ItemBoxes(this TestGame game) =>
            game.Room.Items.Select(item => item.Collider.GetCollider()).ToArray();

        // The solid blocks' hitboxes, which enemies (but Keese and Wallmasters) never overlap
        public static Rectangle[] SolidBlockBoxes(this TestGame game) =>
            game.Room.Blocks.Where(block => block.IsSolid).Select(block => block.Collider.GetCollider()).ToArray();
    }
}
