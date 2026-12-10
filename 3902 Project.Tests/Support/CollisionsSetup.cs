using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;

namespace Tests.Support
{
    // Setting up the specs about projectiles and collisions: Link put exactly where a hit or a push happens (in
    // screen pixels, by his hitbox), the arrow key for each way, and the spin attack
    internal static class CollisionsSetup
    {
        // Long enough to swing the sword (0.2 s) and then charge it (0.7 s), with frames to spare
        private const int FramesToChargeTheSword = 60;

        // Link's hitbox with its top-left corner at corner, wherever that leaves his own top-left corner
        public static TestGame PutLinkHitboxAt(this TestGame game, Point corner)
        {
            ArgumentNullException.ThrowIfNull(game);

            // Placing him where he is brings his hitbox up to date, which it isn't before the first frame
            game.Link.PlaceAt(game.Link.Position);
            Vector2 inset = game.Link.Collider.GetCollider().Location.ToVector2() - game.Link.Position;
            game.Link.PlaceAt(corner.ToVector2() - inset);
            return game;
        }

        // Link's hitbox touching box (without overlapping it) on that side of it, and centred on it the other way
        public static TestGame PutLinkNextTo(this TestGame game, Rectangle box, Direction side)
        {
            ArgumentNullException.ThrowIfNull(game);

            Point size = game.Link.Collider.GetCollider().Size;
            int acrossX = box.Center.X - size.X / 2;
            int acrossY = box.Center.Y - size.Y / 2;
            Point corner = side switch
            {
                Direction.Left => new Point(box.Left - size.X, acrossY),
                Direction.Right => new Point(box.Right, acrossY),
                Direction.Up => new Point(acrossX, box.Top - size.Y),
                _ => new Point(acrossX, box.Bottom)
            };

            return game.PutLinkHitboxAt(corner);
        }

        // Link's hitbox against the side of the room's only pushable block, facing it, ready to push it that way
        public static TestGame ReadyToPush(this TestGame game, Direction way)
        {
            return game.PutLinkNextTo(game.PushableBlockBox(), way.Opposite()).Face(way);
        }

        // The arrow key that walks Link that way
        public static Keys KeyFor(Direction direction)
        {
            return direction switch
            {
                Direction.Up => Keys.Up,
                Direction.Down => Keys.Down,
                Direction.Left => Keys.Left,
                _ => Keys.Right
            };
        }

        // Swings the sword and keeps holding the key until it is charged; he stays charged until it is let go of
        public static TestGame ChargeSword(this TestGame game)
        {
            ArgumentNullException.ThrowIfNull(game);

            return game.Hold(Keys.Z).Step(FramesToChargeTheSword);
        }

        // Letting go of a charged sword: the spin attack starts, and the sword wave flies, in this one frame
        public static TestGame LetGoOfSword(this TestGame game)
        {
            ArgumentNullException.ThrowIfNull(game);

            return game.Release(Keys.Z).Step();
        }

        public static TestGame SpinAttack(this TestGame game)
        {
            return game.ChargeSword().LetGoOfSword();
        }
    }
}
