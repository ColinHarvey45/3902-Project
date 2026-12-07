using Interfaces;
using Microsoft.Xna.Framework;
using Projectiles;
using Rooms;
using Sprites;
using CSE_3902_Project;
using Enemies;

namespace Enemies.Wanderers
{
    // Wanders like other enemies, but sometimes stops to throw a boomerang, and stands still until it comes back.
    // Once Link has found the magic boomerang, every Goriya's boomerang is a magic one
    internal class Goriya : WanderingEnemy, IBoomerangThrower
    {
        private const int ThrowChancePercent = 40; // chance of throwing each time it turns
        private const float BoomerangSpawnDistance = 24f;

        // Three sword hits, as in the NES
        protected const int NormalHealth = 3;

        private readonly ProjectileManager projectiles;
        private readonly bool isBlue;
        private IProjectile boomerang;

        // Its boomerang goes into projectiles, along with everything else flying around the room
        public Goriya(Vector2 startPosition, ProjectileManager projectiles)
            : this(startPosition, projectiles, NormalHealth, isBlue: false)
        {
        }

        // For the blue Goriya (see BlueGoriya), which has its own health and colour
        protected Goriya(Vector2 startPosition, ProjectileManager projectiles, int health, bool isBlue)
            : base(startPosition)
        {
            this.projectiles = projectiles;
            this.isBlue = isBlue;
            Health = new EnemyHealth(health);
            Sprite = CreateSprite();
        }

        // Facing the way it is walking
        private ISprite CreateSprite()
        {
            return isBlue
                ? EnemySpriteFactory.Instance.CreateBlueGoriyaSprite(CurrentDirection)
                : EnemySpriteFactory.Instance.CreateGoriyaSprite(CurrentDirection);
        }

        // Link's magic boomerang hurts it, enough that a second hit kills it
        protected override bool HurtByMagicBoomerang => true;

        // The middle of Goriya, who is one tile big; its boomerang is thrown from just in front of here
        public Vector2 Center => Position + new Vector2(RoomLayout.TileSize / 2f);

        // True until its boomerang is caught (or cleared away when Link leaves the room)
        public bool IsBoomerangOut => projectiles.Contains(boomerang);

        // Stands still while its boomerang is out, and walks about the rest of the time
        protected override void UpdateBehavior(GameTime gameTime)
        {
            if (!IsBoomerangOut)
                Wander(gameTime);

            UpdateCollider();
        }

        protected override void OnDirectionChanged()
        {
            Sprite = CreateSprite();

            if (RandomGenerator.Next(GameSettings.Percent) < ThrowChancePercent)
                ThrowBoomerang();
        }

        private void ThrowBoomerang()
        {
            Vector2 spawnPosition = Center + CurrentDirection * BoomerangSpawnDistance;
            boomerang = ProjectileFactory.CreateGoriyaBoomerang(spawnPosition, CurrentDirection, this, projectiles.BoomerangsAreMagic);
            projectiles.Add(boomerang);
        }
    }
}
