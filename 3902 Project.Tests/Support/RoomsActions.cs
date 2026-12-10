using System.Linq;
using Interfaces;
using Microsoft.Xna.Framework.Input;
using Player;
using Rooms;

namespace Tests.Support
{
    // What the room specs do to a TestGame beyond walking and pressing keys: kill enemies outright (to clear a room
    // without a fight that depends on where they wander), and walk Link out through a doorway into the room beyond
    internal static class RoomsActions
    {
        // More than any enemy's health, so one blow kills it outright (a Zol too, rather than splitting it)
        private const int Overkill = 100;

        // Link starts in the gap in the wall, a little over a tile from the edge of the room, and walks 3 pixels a
        // frame; far more than that, so a door that doesn't let him through fails the spec
        private const int MostFramesToLeave = 60;

        // Far longer than the second the screen takes to scroll
        private const int MostFramesToScroll = 120;

        // Kills enemy where it is, as a blow from its own middle; it is gone from the room, leaving its burst of
        // light, on the next frame. Does nothing to a Blade Trap, which can't be hurt, or to a hidden Wallmaster
        public static TestGame Kill(this TestGame game, IEnemy enemy)
        {
            if (enemy is IDamageable hurtable && enemy.Collider != null)
                hurtable.TakeDamage(Overkill, enemy.Collider.GetCollider().Center.ToVector2());

            return game;
        }

        // Kills every enemy in Link's room that can be killed right now, then runs a frame so they are gone
        public static TestGame KillEveryEnemy(this TestGame game)
        {
            foreach (IEnemy enemy in game.Room.Enemies.ToList())
                game.Kill(enemy);

            return game.Step();
        }

        // Link in the gap in that wall, facing out of the room
        public static TestGame PutLinkInDoorway(this TestGame game, Direction side)
        {
            game.Link.PlaceAt(RoomLayout.EntryPosition(side) + side.ToVector() * RoomLayout.TileSize);
            return game.Face(side);
        }

        // Walks Link out of the room from the gap in that wall, letting go of the key once the screen starts to
        // scroll, and waits until he is playing in the room beyond. Throws if the door doesn't let him out
        public static TestGame WalkOutThrough(this TestGame game, Direction side)
        {
            game.PutLinkInDoorway(side).Hold(KeyFor(side));
            game.StepUntil(() => game.State == "RoomTransition", MostFramesToLeave).ReleaseAll();
            return game.StepUntil(() => game.State == "Playing", MostFramesToScroll);
        }

        // Link on the floor tile just inside the doorway in that wall, where he comes in through it, facing it
        public static TestGame PutLinkJustInside(this TestGame game, Direction side)
        {
            game.Link.PlaceAt(RoomLayout.EntryPosition(side));
            return game.Face(side);
        }

        // Link just inside the doorway in that wall, walking into it for frames, then letting go
        public static TestGame WalkInto(this TestGame game, Direction side, int frames)
        {
            return game.PutLinkJustInside(side).Hold(KeyFor(side)).Step(frames).ReleaseAll();
        }

        // The arrow key that walks Link that way
        public static Keys KeyFor(Direction side)
        {
            return side switch
            {
                Direction.Up => Keys.Up,
                Direction.Down => Keys.Down,
                Direction.Left => Keys.Left,
                _ => Keys.Right
            };
        }
    }
}
