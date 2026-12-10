using System;
using Audio;
using Interfaces;
using Microsoft.Xna.Framework;
using Player;
using Rooms;
using Sprites;

namespace Environment
{
    // Looks like any other square block, but slides one tile when Link pushes against it for half a second, once
    // only, as in the NES; the secret sound plays when it stops. onlyWay, if given, is the one way it can be
    // pushed, like the block in room 15, which only goes up. In room 15 it opens the way to the stairs, and in
    // room 8 it opens the shutter door (see RoomDoors). As in the NES, it can't be pushed until the room's enemies
    // are dead (see MovementCollisions)
    internal sealed class PushableBlock(Vector2 position, Direction? onlyWay = null)
        : Block(position, BlockSpriteFactory.Instance.CreateSquareBlockSprite()), IPushableBlock
    {
        // Counted in whole ticks of game time rather than float seconds, so that it is exactly 30 frames at 60 fps
        private static readonly TimeSpan TimeToPush = TimeSpan.FromMilliseconds(MillisecondsToPush);
        private const int MillisecondsToPush = 500;

        // Slowly, so the push is easy to see: Link, still pushing, walks along right behind it, as walls and blocks
        // keep pushing him back out of it (see MovementCollisions)
        private const float SlideSpeed = 1f; // pixels per frame, so the tile takes just over a second

        // How long Link has been pushing it, and which way; it has to be the same way every frame. frameTime is how
        // long this frame is, from Update, which runs before Link's push each frame
        private Direction pushDirection;
        private TimeSpan timePushed;
        private TimeSpan frameTime;
        private bool pushedSinceLastUpdate;

        private bool hasStartedSliding;
        private Vector2 slideLeft;

        public bool HasMoved => hasStartedSliding && slideLeft == Vector2.Zero;

        public bool PushedBy(Direction direction)
        {
            if (hasStartedSliding || (onlyWay != null && direction != onlyWay))
                return false;

            if (timePushed == TimeSpan.Zero || direction != pushDirection)
            {
                pushDirection = direction;
                timePushed = TimeSpan.Zero;
            }

            pushedSinceLastUpdate = true;
            timePushed += frameTime;
            return timePushed >= TimeToPush;
        }

        public Rectangle Destination(Direction direction)
        {
            Rectangle tile = Collider.GetCollider();
            tile.Offset((direction.ToVector() * RoomLayout.TileSize).ToPoint());
            return tile;
        }

        public void Slide(Direction direction)
        {
            hasStartedSliding = true;
            slideLeft = direction.ToVector() * RoomLayout.TileSize;
        }

        // Link has to keep pushing: a frame without a push starts the count again
        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
            frameTime = gameTime.ElapsedGameTime;
            if (!pushedSinceLastUpdate)
                timePushed = TimeSpan.Zero;
            pushedSinceLastUpdate = false;

            if (slideLeft == Vector2.Zero)
                return;

            Vector2 step = slideLeft.Length() <= SlideSpeed ? slideLeft : Vector2.Normalize(slideLeft) * SlideSpeed;
            Position += step;
            slideLeft -= step;
            Collider.Update(Position);

            if (slideLeft == Vector2.Zero)
                AudioManager.Instance.Play(Sound.Secret);
        }
    }
}
