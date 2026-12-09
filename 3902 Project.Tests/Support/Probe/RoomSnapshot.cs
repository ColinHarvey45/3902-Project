using System;
using System.Collections.Generic;
using System.Linq;
using Enemies;
using Enemies.Bosses;
using Enemies.Traps;
using Interfaces;
using Microsoft.Xna.Framework;
using Player;
using Rooms;
using static System.FormattableString;

namespace Tests.Support.Probe
{
    // Everything in a room, for Snapshot, one line each: the enemies, the NPCs, everything flying, the items lying
    // about, the door in each wall, and the blocks that can be pushed. Each kind is in the room's own order, which
    // decides who moves and hits first. While the room's enemies are appearing the room shows none (see Room.Enemies)
    internal static class RoomSnapshot
    {
        public static IEnumerable<string> Lines(Room room, IReadOnlyList<IProjectile> projectiles)
        {
            return room.Enemies.Select(EnemyLine)
                .Concat(room.Npcs.Select(npc => Invariant($"npc {Labels.Of(npc)} box={Exact.Of(npc.Collider)}")))
                .Concat(projectiles.Select(ProjectileLine))
                .Concat(room.Items.Select(item => Invariant($"item {Labels.Of(item)} box={Exact.Of(item.Collider)}")))
                .Concat(DoorLines(room))
                .Concat(room.Blocks.OfType<IPushableBlock>().Select(PushableLine));
        }

        // hp is "-" for an enemy that can't be hurt (the Blade Trap)
        private static string EnemyLine(IEnemy enemy)
        {
            string hitPoints = PrivateReads.HitPoints(enemy) is int left ? Invariant($"{left}") : "-";
            return Invariant($"enemy {Labels.Of(enemy)} at={Exact.Of(PositionOf(enemy))} ")
                + Invariant($"box={Exact.Of(enemy.Collider)} hp={hitPoints}") + EnemyFlags(enemy);
        }

        // Only what each kind of enemy can be: flashing from a hit, hiding in the wall, holding Link
        private static string EnemyFlags(IEnemy enemy)
        {
            string flags = enemy is IDamageable hurtable ? Invariant($" flashing={hurtable.IsInvincible}") : "";
            if (enemy is IHidingEnemy hiding)
                flags += Invariant($" hidden={hiding.IsHidden}");
            if (enemy is ILinkGrabber grabber)
                flags += Invariant($" holding={grabber.IsHoldingLink}");

            return flags;
        }

        // Every enemy has a position, but each kind keeps its own; if the refactor gives IEnemy one, use that instead
        private static Vector2 PositionOf(IEnemy enemy)
        {
            return enemy switch
            {
                WanderingEnemy wanderer => wanderer.Position,
                BladeTrap trap => trap.Position,
                Aquamentus boss => boss.Position,
                _ => throw new KeyNotFoundException(
                    $"The probe doesn't know where a {Labels.Of(enemy)} is: add it to RoomSnapshot.PositionOf")
            };
        }

        private static string ProjectileLine(IProjectile projectile)
        {
            return Invariant($"projectile {Labels.Of(projectile)} owner={projectile.Owner} ")
                + Invariant($"box={Exact.Of(projectile.Collider)} blast={projectile.IsBlast} finished={projectile.IsFinished}");
        }

        // Up, down, left, right; a room seen from the side has none
        private static IEnumerable<string> DoorLines(Room room)
        {
            return Enum.GetValues<Direction>()
                .Where(side => room.DoorOn(side) != null)
                .Select(side => DoorLine(side, room.DoorOn(side)));
        }

        private static string DoorLine(Direction side, IBlock door)
        {
            string label = Invariant($"door {side} {Labels.Of(door)}");
            return door switch
            {
                ILockedDoor locked => label + Invariant($" locked={locked.IsLocked}"),
                IShutterDoor shutter => label + Invariant($" open={shutter.IsOpen}"),
                IBombableWall cracked => label + Invariant($" open={cracked.IsOpen}"),
                _ => label
            };
        }

        private static string PushableLine(IPushableBlock block)
        {
            return Invariant($"pushable box={Exact.Of(block.Collider)} moved={block.HasMoved}");
        }
    }
}
