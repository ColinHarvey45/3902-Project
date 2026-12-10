using System;
using System.Collections.Generic;
using System.Linq;
using Audio;
using Interfaces;
using Microsoft.Xna.Framework;
using Player;
using Rooms;
using Tests.Support.Probe;

namespace Tests.Support
{
    // Reads for the specs about projectiles and collisions that TestGame doesn't give: Link's hitbox and whether he
    // is flashing, what is flying, the items left, and the snapshot's lines for doors and pushable blocks (see
    // Probe/RoomSnapshot), whose text never changes
    internal static class CollisionsProbe
    {
        public static Rectangle LinkHitbox(this TestGame game)
        {
            ArgumentNullException.ThrowIfNull(game);

            return game.Link.Collider.GetCollider();
        }

        // Healthy, or Damaged while he flashes after a hit and nothing can hurt him again
        public static string LinkHealthLabel(this TestGame game)
        {
            ArgumentNullException.ThrowIfNull(game);

            return Labels.Of(game.LinkBody.HealthState);
        }

        // How many with that label (see Probe/Labels) are flying, Link's and the enemies'
        public static int CountFlying(this TestGame game, string label)
        {
            ArgumentNullException.ThrowIfNull(game);

            return game.Projectiles.Count(each => Labels.Of(each) == label);
        }

        public static int ItemsLeft(this TestGame game)
        {
            ArgumentNullException.ThrowIfNull(game);

            return game.Room.Items.Count;
        }

        // The labels of the items lying in the room, in the room's order
        public static IReadOnlyList<string> ItemLabels(this TestGame game)
        {
            ArgumentNullException.ThrowIfNull(game);

            return game.Room.Items.Select(Labels.Of).ToList();
        }

        // E.g. "door Up KeyholeLockedDoor locked=True", for the room with that file name
        public static string DoorLine(this TestGame game, string roomName, Direction side)
        {
            ArgumentNullException.ThrowIfNull(game);

            return RoomSnapshot.Lines(game.RoomNamed(roomName), [])
                .Single(line => line.StartsWith($"door {side} ", StringComparison.Ordinal));
        }

        // E.g. "pushable box=448,544,64,64 moved=False", for the only pushable block in Link's room
        public static string PushableBlockLine(this TestGame game)
        {
            ArgumentNullException.ThrowIfNull(game);

            return RoomSnapshot.Lines(game.Room, []).Single(line => line.StartsWith("pushable ", StringComparison.Ordinal));
        }

        public static Rectangle PushableBlockBox(this TestGame game)
        {
            ArgumentNullException.ThrowIfNull(game);

            return game.Room.Blocks.OfType<IPushableBlock>().Single().Collider.GetCollider();
        }

        // Only the sounds played (not the music or the alarm), in the order they were asked for
        public static IReadOnlyList<Sound> SoundsInFrame(this TestGame game, int frame)
        {
            ArgumentNullException.ThrowIfNull(game);

            return game.Sounds.InFrame(frame)
                .Where(request => request.Name == nameof(AudioManager.Play))
                .Select(request => (Sound)request.Argument)
                .ToList();
        }

        // A floor tile, as a box: its top-left corner (halves allowed, as in the room files) and a tile each way
        public static Rectangle Tile(float column, float row)
        {
            Point corner = RoomLayout.TilePosition(column, row).ToPoint();
            return new Rectangle(corner.X, corner.Y, RoomLayout.TileSize, RoomLayout.TileSize);
        }
    }
}
