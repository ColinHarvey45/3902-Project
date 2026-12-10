using System;
using System.Collections.Generic;
using System.Linq;
using Interfaces;
using Microsoft.Xna.Framework;
using Tests.Support.Probe;

namespace Tests.Support
{
    // What the specs about Link and his items read from a TestGame beyond its own accessors: whether he is flashing
    // from a hit, his hitbox, what he carries, what is flying and what is lying in the room. Kept here, so that if
    // the refactor moves any of it, only this file changes
    internal static class PlayerReads
    {
        // Healthy, or Damaged while he flashes from a hit (see Probe/Labels)
        public static string LinkHealth(this TestGame game) => Labels.Of(game.LinkBody.HealthState);

        public static Rectangle LinkBox(this TestGame game) => game.Link.Collider.GetCollider();

        public static int Rupees(this TestGame game) => game.Link.Inventory.Rupees;
        public static int DoorKeys(this TestGame game) => game.Link.Inventory.Keys;
        public static int Bombs(this TestGame game) => game.Link.Inventory.Bombs;
        public static bool HasMap(this TestGame game) => game.Link.Inventory.HasMap;
        public static bool HasCompass(this TestGame game) => game.Link.Inventory.HasCompass;
        public static bool HasMagicBoomerang(this TestGame game) => game.Link.Inventory.HasMagicBoomerang;
        public static bool HasTriforce(this TestGame game) => game.Link.Inventory.HasTriforce;

        // The label of everything flying (see Probe/Labels), in the order it was fired
        public static IReadOnlyList<string> Flying(this TestGame game)
        {
            return game.Projectiles.Select(Labels.Of).ToList();
        }

        public static int CountFlying(this TestGame game, string label)
        {
            return game.Projectiles.Count(projectile => Labels.Of(projectile) == label);
        }

        // The hitbox of the one thing flying with that label. Throws unless there is exactly one, with a hitbox
        public static Rectangle BoxOf(this TestGame game, string label)
        {
            IProjectile projectile = game.Projectiles.Single(each => Labels.Of(each) == label);
            return projectile.Collider?.GetCollider()
                ?? throw new InvalidOperationException($"The {label} has no hitbox yet");
        }

        // The hitboxes of everything flying with that label, in the order it was fired (a bomb has none until it goes
        // off)
        public static IReadOnlyList<Rectangle> BoxesOf(this TestGame game, string label)
        {
            return game.Projectiles.Where(projectile => Labels.Of(projectile) == label && projectile.Collider != null)
                .Select(projectile => projectile.Collider.GetCollider()).ToList();
        }

        // The label of every item lying in Link's room, in the room's order
        public static IReadOnlyList<string> ItemsLying(this TestGame game)
        {
            return game.Room.Items.Select(Labels.Of).ToList();
        }

        // The hitbox of the one item lying in Link's room
        public static Rectangle ItemBox(this TestGame game)
        {
            return game.Room.Items.Single().Collider.GetCollider();
        }

        // The label of every enemy in Link's room that is still there (none while they are appearing)
        public static IReadOnlyList<string> EnemiesLeft(this TestGame game)
        {
            return game.Room.Enemies.Select(Labels.Of).ToList();
        }

        // The hit points of the room's first enemy (see Probe/PrivateReads)
        public static int? FirstEnemysHitPoints(this TestGame game)
        {
            IEnemy enemy = game.Room.Enemies[0];
            return PrivateReads.HitPoints(enemy);
        }
    }
}
