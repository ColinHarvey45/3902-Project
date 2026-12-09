using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Player;
using CSE_3902_Project;

namespace Sprites
{
    // Builds the sprites for things that are thrown, fired or placed: arrows, boomerangs, Link's sword wave, bombs
    internal sealed class ProjectileSpriteFactory
    {
        private const float BoomerangFrameTime = 0.1f;
        private const float ExplosionFrameTime = 0.1f;

        // --- Link sheet ---
        private static readonly Rectangle ArrowUpFrame = new(3, 175, 5, 16);
        private static readonly Rectangle ArrowRightFrame = new(10, 180, 16, 5);
        private static readonly Rectangle[] LinkBoomerangFrames = [new(64, 179, 9, 8), new(73, 179, 9, 8), new(82, 179, 9, 8)];
        // The magic boomerang's three frames, like the boomerang's, a little further along the sheet
        private static readonly Rectangle[] MagicBoomerangFrames = [new(91, 179, 9, 8), new(100, 179, 9, 8), new(109, 179, 9, 8)];

        // The wave, 16 x 16: blue arcs flying up (turned over for down) and flying right (turned over for left)
        private static readonly Rectangle WaveUpFrame = new(222, 144, 16, 16);
        private static readonly Rectangle WaveRightFrame = new(290, 144, 16, 16);
        private static readonly Rectangle BombFrame = new(129, 175, 8, 14);
        private static readonly Rectangle[] ExplosionFrames = [new(138, 175, 16, 16), new(155, 175, 16, 16), new(172, 175, 16, 16)];

        // Shifts the 16px-wide smoke cloud left so it is centred on the 8px-wide bomb
        private static readonly Vector2 ExplosionOffset = new(-4, 0);

        // --- Enemy sheet ---
        private static readonly Rectangle[] GoriyaBoomerangFrames = [new(290, 15, 9, 8), new(299, 15, 9, 8), new(308, 15, 9, 8)];

        // --- Bosses sheet: Aquamentus's fireball cycles through four colours ---
        private const float FireballFrameTime = 0.05f;
        private static readonly Rectangle[] FireballFrames = [new(101, 4, 8, 10), new(110, 4, 8, 10), new(119, 4, 8, 10), new(128, 4, 8, 10)];

        private Texture2D linkTexture;
        private Texture2D enemyTexture;
        private Texture2D bossTexture;

        public static ProjectileSpriteFactory Instance { get; } = new ProjectileSpriteFactory();

        private ProjectileSpriteFactory()
        {
        }

        public void LoadAllTextures(ContentManager content)
        {
            linkTexture = content.Load<Texture2D>(ContentNames.LinkSheet);
            enemyTexture = content.Load<Texture2D>(ContentNames.DungeonEnemiesSheet);
            bossTexture = content.Load<Texture2D>(ContentNames.BossesSheet);
        }

        // Arrows and boomerangs are drawn centred on their position, so they can be fired from
        // the middle of whoever fires them and fly back to it
        public ISprite CreateArrowSprite(Direction direction)
        {
            SpriteFrame frame = direction switch
            {
                Direction.Up => Centred(ArrowUpFrame),
                Direction.Down => Centred(ArrowUpFrame, SpriteEffects.FlipVertically),
                Direction.Left => Centred(ArrowRightFrame, SpriteEffects.FlipHorizontally),
                _ => Centred(ArrowRightFrame)
            };

            return new Sprite(linkTexture, frame);
        }

        public ISprite CreateLinkBoomerangSprite()
        {
            return new Sprite(linkTexture, FullTurn(LinkBoomerangFrames), BoomerangFrameTime, loops: true);
        }

        // Blue, and used for Goriya's too once Link has found it
        public ISprite CreateMagicBoomerangSprite()
        {
            return new Sprite(linkTexture, FullTurn(MagicBoomerangFrames), BoomerangFrameTime, loops: true);
        }

        public ISprite CreateWaveSprite(Direction direction)
        {
            SpriteFrame frame = direction switch
            {
                Direction.Up => Centred(WaveUpFrame),
                Direction.Down => Centred(WaveUpFrame, SpriteEffects.FlipVertically),
                Direction.Left => Centred(WaveRightFrame, SpriteEffects.FlipHorizontally),
                _ => Centred(WaveRightFrame)
            };

            return new Sprite(linkTexture, frame);
        }

        public ISprite CreateBombSprite()
        {
            return new Sprite(linkTexture, new SpriteFrame(BombFrame));
        }

        public ISprite CreateExplosionSprite()
        {
            SpriteFrame[] frames = new SpriteFrame[ExplosionFrames.Length];
            for (int i = 0; i < frames.Length; i++)
                frames[i] = new SpriteFrame(ExplosionFrames[i], SpriteEffects.None, ExplosionOffset);

            return new Sprite(linkTexture, frames, ExplosionFrameTime, loops: false);
        }

        public ISprite CreateGoriyaBoomerangSprite()
        {
            return new Sprite(enemyTexture, FullTurn(GoriyaBoomerangFrames), BoomerangFrameTime, loops: true);
        }

        public ISprite CreateFireballSprite()
        {
            return new Sprite(bossTexture, SpriteFrame.FromSources(FireballFrames), FireballFrameTime, loops: true);
        }

        // The sheet has a boomerang turning through half a circle in three frames; for a full turn they are followed by
        // the same three turned upside down and round (the other half of the circle), all centred on the position
        private static SpriteFrame[] FullTurn(Rectangle[] halfTurn)
        {
            SpriteFrame[] frames = new SpriteFrame[halfTurn.Length * 2];
            for (int i = 0; i < halfTurn.Length; i++)
            {
                frames[i] = Centred(halfTurn[i]);
                frames[i + halfTurn.Length] = Centred(halfTurn[i], SpriteEffects.FlipHorizontally | SpriteEffects.FlipVertically);
            }

            return frames;
        }

        // Shifted up and left by half its size, so it is drawn centred on the position it is given
        private static SpriteFrame Centred(Rectangle source, SpriteEffects effects = SpriteEffects.None)
        {
            return new SpriteFrame(source, effects, new Vector2(-source.Width / 2f, -source.Height / 2f));
        }

        private static SpriteFrame[] Centred(Rectangle[] sources)
        {
            SpriteFrame[] frames = new SpriteFrame[sources.Length];
            for (int i = 0; i < frames.Length; i++)
                frames[i] = Centred(sources[i]);

            return frames;
        }
    }
}
