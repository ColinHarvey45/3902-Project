using System;
using System.Collections.Generic;
using System.Linq;
using Interfaces;
using Microsoft.Xna.Framework;
using Rooms;
using Tests.Support.Probe;

namespace Tests.Support
{
    // One enemy of the room Link is in, followed by reference (the room's list shifts as enemies die), so the specs
    // about collisions can read where it is and how hurt it is without naming the game's enemy classes
    internal sealed class CollisionsEnemy
    {
        private readonly TestGame game;
        private readonly IEnemy enemy;

        private CollisionsEnemy(TestGame game, IEnemy enemy)
        {
            this.game = game;
            this.enemy = enemy;
        }

        // In the order of the room file's Enemy lines. The room's enemies have to have appeared
        public static CollisionsEnemy At(TestGame game, int index)
        {
            ArgumentNullException.ThrowIfNull(game);

            return new CollisionsEnemy(game, game.Room.Enemies[index]);
        }

        public static IReadOnlyList<CollisionsEnemy> All(TestGame game)
        {
            ArgumentNullException.ThrowIfNull(game);

            return game.Room.Enemies.Select(each => new CollisionsEnemy(game, each)).ToList();
        }

        public string Label => Labels.Of(enemy);

        // Empty while it has no hitbox (a Wallmaster in the wall)
        public Rectangle Box => enemy.Collider?.GetCollider() ?? Rectangle.Empty;

        // The floor it takes up, which walls and blocks stop: its hitbox, grown about its middle to a whole tile
        public Rectangle Tile
        {
            get
            {
                Rectangle box = Box;
                int width = Math.Max(box.Width, RoomLayout.TileSize);
                int height = Math.Max(box.Height, RoomLayout.TileSize);
                return new Rectangle(box.Center.X - width / 2, box.Center.Y - height / 2, width, height);
            }
        }

        // null for an enemy that can't be hurt (the Blade Trap)
        public int? HitPoints => PrivateReads.HitPoints(enemy);

        // False once it has died and been taken out of the room
        public bool IsInRoom => game.Room.Enemies.Contains(enemy);

        // Flashing from a hit, when nothing can hurt it again for a moment
        public bool IsFlashing => enemy is IDamageable { IsInvincible: true };

        public bool IsHidden => enemy is IHidingEnemy { IsHidden: true };
        public bool IsHoldingLink => enemy is ILinkGrabber { IsHoldingLink: true };
    }
}
