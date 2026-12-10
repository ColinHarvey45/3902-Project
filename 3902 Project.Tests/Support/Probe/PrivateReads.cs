using System;
using System.Linq;
using System.Reflection;
using Enemies;
using Interfaces;
using Microsoft.Xna.Framework;
using Projectiles;
using Rooms;
using UI;

namespace Tests.Support.Probe
{
    // Every read of the game's private members, by reflection, kept in this one file so the refactor can see (and
    // update) them all together. Each is here only because the game doesn't show it any other way:
    //   1. RoomManager's ProjectileManager (a private field, found by its type): every projectile in the room. Link,
    //      the enemies and the fires all share it, and nothing hands it out
    //   2. Room.IsAppearing (a private property): true while the puffs of smoke play as Link comes into a room
    //   3. The EnemyHealth each enemy keeps (found by its type: DamageableEnemy's protected Health property, and
    //      Aquamentus's private health field): its hit points
    //   4. QuitButton.Area (a private static field): where the QUIT button is, to click it
    // If the refactor makes any of these public, read it directly instead and take it off this list
    internal static class PrivateReads
    {
        private const BindingFlags OwnInstanceMembers =
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        private const BindingFlags StaticMembers = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

        public static ProjectileManager Projectiles(RoomManager rooms)
        {
            return FieldOfType<ProjectileManager>(rooms)
                ?? throw Missing("RoomManager's ProjectileManager field");
        }

        public static bool IsAppearing(Room room)
        {
            PropertyInfo property = typeof(Room).GetProperty("IsAppearing", OwnInstanceMembers)
                ?? throw Missing("Room.IsAppearing");

            return (bool)property.GetValue(room);
        }

        // null for an enemy that has no health, like the Blade Trap
        public static int? HitPoints(IEnemy enemy)
        {
            return FieldOfType<EnemyHealth>(enemy)?.HitPoints;
        }

        public static Rectangle QuitButtonArea()
        {
            FieldInfo field = typeof(QuitButton).GetField("Area", StaticMembers)
                ?? throw Missing("QuitButton.Area");

            return (Rectangle)field.GetValue(null);
        }

        // The value of the first field of type T that target's class, or a class it comes from, declares (an
        // auto-property's hidden field counts); null if there is none
        private static T FieldOfType<T>(object target) where T : class
        {
            for (Type type = target.GetType(); type != null; type = type.BaseType)
            {
                FieldInfo field = type.GetFields(OwnInstanceMembers).FirstOrDefault(each => each.FieldType == typeof(T));
                if (field != null)
                    return (T)field.GetValue(target);
            }

            return null;
        }

        private static MissingMemberException Missing(string what)
        {
            return new MissingMemberException($"The probe can't find {what} any more: update Probe/PrivateReads");
        }
    }
}
