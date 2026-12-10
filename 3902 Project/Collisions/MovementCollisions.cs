using System;
using System.Collections.Generic;
using System.Linq;
using CSE_3902_Project;
using Interfaces;
using Microsoft.Xna.Framework;
using Player;
using Projectiles;
using Rooms;

namespace Collisions
{
    // Moving about: walls, blocks and NPCs stopping Link (who sidesteps round corners and pushes blocks), walls and
    // blocks stopping enemies, and projectiles ending at them
    internal static class MovementCollisions
    {
        // Link steps round a corner as fast as he walks
        private const int SidestepSpeed = (int)GameSettings.LinkWalkSpeed;

        // Link can't walk into a wall, a solid block (closed doors included) or an NPC: he is pushed straight back out
        public static void WallsBlocksAndNpcsStopLink(IPlayer link, Room room)
        {
            List<Rectangle> obstacles = [.. Obstacles(room), .. room.Npcs.Select(npc => npc.Collider.GetCollider())];
            Vector2 pushedBack = Vector2.Zero;

            foreach (Rectangle obstacle in obstacles)
            {
                Vector2 push = ObstacleGeometry.PushOut(link.Collider.GetCollider(), obstacle);
                if (push != Vector2.Zero)
                {
                    link.Push(push);
                    pushedBack += push;
                }
            }

            LinkPushesBlocks(link, room, obstacles, pushedBack);
            LinkSidestepsCorners(link, obstacles, pushedBack);
        }

        // Link walking straight into a pushable block pushes it; once he has pushed long enough it slides a tile,
        // as long as that tile is clear floor. As in the NES, blocks won't move until the room is cleared
        private static void LinkPushesBlocks(IPlayer link, Room room, List<Rectangle> obstacles, Vector2 pushedBack)
        {
            if (!room.IsCleared || !WasStoppedGoingStraight(pushedBack))
                return;

            Direction pushing = (-pushedBack).ToDirection();
            Rectangle reach = link.Collider.GetCollider();
            reach.Offset(pushing.ToVector().ToPoint());

            foreach (IBlock block in room.Blocks)
            {
                if (block is not IPushableBlock pushable || !reach.Intersects(pushable.Collider.GetCollider())
                    || !pushable.PushedBy(pushing))
                    continue;

                Rectangle itself = pushable.Collider.GetCollider();
                Rectangle destination = pushable.Destination(pushing);
                bool clear = RoomLayout.FloorBounds.Contains(destination)
                    && !obstacles.Exists(obstacle => obstacle != itself && obstacle.Intersects(destination))
                    && !room.Enemies.Any(enemy => enemy.Collider != null && enemy.Collider.GetCollider().Intersects(destination));

                if (clear)
                    pushable.Slide(pushing);
            }
        }

        // Whether Link was pushed back along just one axis, so he was stopped going straight up, down, left or right
        private static bool WasStoppedGoingStraight(Vector2 pushedBack)
        {
            return !(pushedBack == Vector2.Zero || (pushedBack.X != 0 && pushedBack.Y != 0));
        }

        // Link walking into the corner of a wall or block, with most of him past it already, steps sideways round
        // it instead of stopping dead, as in the NES, where he lines up with the gaps between blocks as he turns.
        // pushedBack is how far he was just pushed back out of things, which is the opposite way to where he was going
        private static void LinkSidestepsCorners(IPlayer link, List<Rectangle> obstacles, Vector2 pushedBack)
        {
            if (!WasStoppedGoingStraight(pushedBack))
                return;

            Point forward = new(-Math.Sign(pushedBack.X), -Math.Sign(pushedBack.Y));
            Point sideways = new(Math.Abs(forward.Y), Math.Abs(forward.X));
            Rectangle box = link.Collider.GetCollider();

            int towards = ObstacleGeometry.SidestepToGetPast(box, forward, sideways, obstacles) ?? int.MaxValue;
            int away = ObstacleGeometry.SidestepToGetPast(box, forward, new Point(-sideways.X, -sideways.Y), obstacles) ?? int.MaxValue;

            // Whichever way is shorter. If neither works, or both are as far, he is square on to it and stays stopped
            if (towards == away)
                return;

            int direction = towards < away ? 1 : -1;
            int distance = Math.Min(towards, away);
            link.Push(sideways.ToVector2() * direction * Math.Min(SidestepSpeed, distance));
        }

        // Enemies can't walk into walls or solid blocks either; each one decides what to do instead. What is stopped
        // is the floor each one takes up, which is a whole tile for most of them, as in the NES, where they move from
        // tile to tile: their hitboxes are smaller than their pictures, which would otherwise sink into blocks
        public static void WallsAndBlocksStopEnemies(Room room)
        {
            List<Rectangle> obstacles = [.. Obstacles(room)];

            foreach (IEnemy enemy in room.Enemies)
            {
                if (enemy.Collider == null)
                    continue;

                Vector2 push = ObstacleGeometry.WayOut(ObstacleGeometry.FloorTakenUp(enemy.Collider.GetCollider()), obstacles);
                if (push != Vector2.Zero)
                    enemy.OnBlocked(push);
            }
        }

        // Arrows and fireballs end at walls and solid blocks, and boomerangs turn back
        public static void ProjectilesHitWallsAndBlocks(Room room, ProjectileManager projectiles)
        {
            foreach (IProjectile projectile in projectiles.ActiveProjectiles)
            {
                if (projectile.IsFinished || projectile.Collider == null)
                    continue;

                Rectangle box = projectile.Collider.GetCollider();
                if (Obstacles(room).Any(obstacle => obstacle.Intersects(box)))
                    projectile.Hit();
            }
        }

        // The room's walls (and the strips just outside it), and every solid block, closed doors included
        private static IEnumerable<Rectangle> Obstacles(Room room)
        {
            foreach (Rectangle wall in room.Walls)
                yield return wall;

            foreach (IBlock block in room.Blocks)
            {
                if (block.IsSolid)
                    yield return block.Collider.GetCollider();
            }
        }
    }
}
