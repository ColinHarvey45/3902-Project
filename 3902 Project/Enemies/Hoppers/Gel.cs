using Microsoft.Xna.Framework;
using Rooms;
using Sprites;
using Enemies;

namespace Enemies.Hoppers
{
    // Darts a whole tile at a time, fast, with only a moment's rest in between, shaking on the spot while it
    // waits, as in the NES
    internal sealed class Gel : HoppingEnemy
    {
        private const float GelHopSpeed = 4f; // pixels per frame

        // Just long enough at that speed to cover exactly one tile, at the game's fixed frame rate
        private const float FramesPerSecond = 60f;
        private const float GelHopTime = RoomLayout.TileSize / GelHopSpeed / FramesPerSecond; // seconds

        private const float GelShortestRest = 0.05f; // seconds
        private const float GelLongestRest = 0.4f; // seconds

        // While it rests it shakes from side to side, one sheet pixel, changing side every couple of frames.
        // Only the picture moves; its hitbox stays where it is
        private const int FramesOnEachSide = 2;
        private static readonly Vector2 Shake = new(Sprites.Sprite.Scale, 0);

        // Its picture is a blob 8 sheet pixels across, in the top corner of its frame; drawn this far in, the blob is
        // in the middle of its tile, as in the NES, and its hitbox is centred on the tile too. So, like every other
        // enemy, it takes up its whole tile, and stops a little short of blocks rather than sinking into them
        private static readonly Vector2 BlobInMiddle = new(3 * Sprites.Sprite.Scale, 3 * Sprites.Sprite.Scale);
        private const int GelColliderWidth = (int)(9 * Sprites.Sprite.Scale);
        private const int GelColliderHeight = (int)(12 * Sprites.Sprite.Scale);
        private static readonly Rectangle GelHitbox = new((RoomLayout.TileSize - GelColliderWidth) / 2,
            (RoomLayout.TileSize - GelColliderHeight) / 2, GelColliderWidth, GelColliderHeight);

        private static readonly HopStyle GelHops = new(GelHopSpeed, GelHopTime, GelShortestRest, GelLongestRest);

        // fromSplit is true for the two Gels a Zol splits into, which can't be hurt for a moment (see Zol)
        public Gel(Vector2 startPosition, bool fromSplit = false)
            : base(startPosition, GelHops, GelHitbox)
        {
            Sprite = EnemySpriteFactory.Instance.CreateGelSprite();

            if (fromSplit)
                Health.StartGracePeriod();
        }

        protected override bool KilledByBoomerang => true;

        protected override Vector2 DrawOffset => BlobInMiddle + ((FramesRested / FramesOnEachSide) % 2 == 1 ? Shake : Vector2.Zero);
    }
}
