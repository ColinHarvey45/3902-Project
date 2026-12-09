using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using CSE_3902_Project;
using System;

namespace Sprites
{
    // Builds every enemy sprite: regular enemies from the dungeon enemies sheet, bosses from the bosses sheet
    internal sealed class EnemySpriteFactory
    {
        private const float WalkFrameTime = 0.15f;
        private const float BossWalkFrameTime = 0.3f;

        // The Gel wobbles three times as fast as the others walk, so it looks as twitchy as it does in the NES
        private const float GelFrameTime = 0.05f; // seconds

        private static readonly Rectangle StalfosFrame = new(1, 59, 16, 16);
        private static readonly Rectangle[] ZolFrames = [new(77, 11, 16, 16), new(93, 11, 16, 16)];
        private static readonly Rectangle[] GelFrames = [new(0, 15, 9, 16), new(9, 15, 9, 16)];
        private static readonly Rectangle[] KeeseFrames = [new(183, 14, 16, 16), new(199, 14, 16, 16)];

        private static readonly Rectangle GoriyaDownFrame = new(224, 11, 16, 16);
        private static readonly Rectangle GoriyaUpFrame = new(240, 11, 16, 16);
        private static readonly Rectangle[] GoriyaRightFrames = [new(256, 11, 16, 16), new(274, 11, 16, 16)];

        // The blue Goriya has the same frames as the red one, this many pixels further down the sheet
        private const int BlueGoriyaRowOffset = 17;

        private static readonly Rectangle[] WallmasterFrames = [new(393, 11, 16, 16), new(409, 11, 16, 16)];
        private static readonly Rectangle BladeTrapFrame = new(164, 59, 16, 16);

        // --- Bosses sheet ---
        // On the sheet the mouth-open pair comes first, then the mouth-closed pair
        private static readonly Rectangle[] AquamentusFrames = [new(51, 1, 24, 32), new(76, 1, 24, 32)];
        private static readonly Rectangle[] AquamentusMouthOpenFrames = [new(1, 1, 24, 32), new(26, 1, 24, 32)];

        // --- Enemy death sheet: a burst of light that shrinks away ---
        private static readonly Rectangle[] DeathPuffFrames = [new(0, 0, 16, 16), new(16, 0, 16, 16), new(32, 0, 16, 16), new(48, 0, 15, 16)];
        private const float DeathPuffFrameTime = 0.08f;

        // --- Spawn cloud sheet: a puff of smoke that thins away as an enemy appears from it ---
        private static readonly Rectangle[] SpawnCloudFrames = [new(0, 0, 16, 16), new(16, 0, 16, 16), new(32, 0, 16, 16)];
        private const float SpawnCloudTime = 0.5f; // seconds, all three frames
        private static readonly float SpawnCloudFrameTime = SpawnCloudTime / SpawnCloudFrames.Length;

        private Texture2D texture;
        private Texture2D bossTexture;
        private Texture2D deathTexture;
        private Texture2D spawnCloudTexture;

        public static EnemySpriteFactory Instance { get; } = new EnemySpriteFactory();

        private EnemySpriteFactory()
        {
        }

        public void LoadAllTextures(ContentManager content)
        {
            texture = content.Load<Texture2D>(ContentNames.DungeonEnemiesSheet);
            bossTexture = content.Load<Texture2D>(ContentNames.BossesSheet);
            deathTexture = content.Load<Texture2D>(ContentNames.EnemyDeathSheet);
            spawnCloudTexture = content.Load<Texture2D>(ContentNames.SpawnCloudSheet);
        }

        // Plays once, then IsFinished
        public ISprite CreateDeathPuffSprite()
        {
            return new Sprite(deathTexture, SpriteFrame.FromSources(DeathPuffFrames), DeathPuffFrameTime, loops: false);
        }

        // Plays once, then IsFinished
        public ISprite CreateSpawnCloudSprite()
        {
            return new Sprite(spawnCloudTexture, SpriteFrame.FromSources(SpawnCloudFrames), SpawnCloudFrameTime, loops: false);
        }

        public ISprite CreateStalfosSprite()
        {
            return Walking(SpriteFrame.Flicker(StalfosFrame));
        }

        public ISprite CreateZolSprite()
        {
            return Walking(SpriteFrame.FromSources(ZolFrames));
        }

        public ISprite CreateGelSprite()
        {
            return new Sprite(texture, SpriteFrame.FromSources(GelFrames), GelFrameTime, loops: true);
        }

        public ISprite CreateKeeseSprite()
        {
            return Walking(SpriteFrame.FromSources(KeeseFrames));
        }

        // Goriya has a different look for each way it can walk
        public ISprite CreateGoriyaSprite(Vector2 direction)
        {
            return GoriyaSprite(direction, 0);
        }

        public ISprite CreateBlueGoriyaSprite(Vector2 direction)
        {
            return GoriyaSprite(direction, BlueGoriyaRowOffset);
        }

        // rowOffset is how far down the sheet the colour of Goriya is from the red one
        private Sprite GoriyaSprite(Vector2 direction, int rowOffset)
        {
            if (direction.Y < 0)
                return Walking(SpriteFrame.Flicker(Lowered(GoriyaUpFrame, rowOffset)));
            if (direction.Y > 0)
                return Walking(SpriteFrame.Flicker(Lowered(GoriyaDownFrame, rowOffset)));

            Rectangle[] rightFrames = Array.ConvertAll(GoriyaRightFrames, frame => Lowered(frame, rowOffset));
            if (direction.X < 0)
                return Walking(SpriteFrame.FromSources(rightFrames, SpriteEffects.FlipHorizontally));

            return Walking(SpriteFrame.FromSources(rightFrames));
        }

        private static Rectangle Lowered(Rectangle source, int pixels)
        {
            return new Rectangle(source.X, source.Y + pixels, source.Width, source.Height);
        }

        // A hand that opens and closes as it moves
        public ISprite CreateWallmasterSprite()
        {
            return Walking(SpriteFrame.FromSources(WallmasterFrames));
        }

        public ISprite CreateBladeTrapSprite()
        {
            return new Sprite(texture, new SpriteFrame(BladeTrapFrame));
        }

        public ISprite CreateAquamentusSprite()
        {
            return new Sprite(bossTexture, SpriteFrame.FromSources(AquamentusFrames), BossWalkFrameTime, loops: true);
        }

        // The same walk, with its mouth open while it breathes fireballs
        public ISprite CreateAquamentusMouthOpenSprite()
        {
            return new Sprite(bossTexture, SpriteFrame.FromSources(AquamentusMouthOpenFrames), BossWalkFrameTime, loops: true);
        }

        private Sprite Walking(SpriteFrame[] frames)
        {
            return new Sprite(texture, frames, WalkFrameTime, loops: true);
        }
    }
}
