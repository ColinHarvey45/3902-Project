using Audio;
using Interfaces;
using Microsoft.Xna.Framework;
using Projectiles;
using System;

namespace Player
{
    // Fires Link's arrows, throws his boomerang and places his bombs, keeping to the rules for each: a cooldown
    // between arrows, one boomerang out at a time, and a bomb used up each time
    internal sealed class LinkItemUser(Link link, ProjectileManager projectiles)
    {
        private const float ArrowCooldown = 0.5f; // seconds until he can fire another arrow
        private static readonly Vector2 BombTileOffset = new(16, 4); // centres the 8x14 bomb inside its tile

        private float arrowCooldownLeft;

        // His boomerang, while it is out
        private IProjectile boomerang;

        public void Update(GameTime gameTime)
        {
            arrowCooldownLeft = Math.Max(0f, arrowCooldownLeft - (float)gameTime.ElapsedGameTime.TotalSeconds);
        }

        public void Use(SecondaryItem item)
        {
            switch (item)
            {
                case SecondaryItem.Arrow:
                    FireArrow();
                    break;
                case SecondaryItem.Boomerang:
                    ThrowBoomerang();
                    break;
                case SecondaryItem.Bomb:
                    PlaceBomb();
                    break;
            }
        }

        private void FireArrow()
        {
            if (arrowCooldownLeft > 0) return;

            arrowCooldownLeft = ArrowCooldown;
            projectiles.Add(ProjectileFactory.CreateArrow(link.Center, link.Facing));
            AudioManager.Instance.Play(Sound.ArrowBoomerang);
        }

        // Link can throw again once his boomerang is caught (or cleared away when he leaves the room)
        private void ThrowBoomerang()
        {
            if (projectiles.Contains(boomerang)) return;

            boomerang = ProjectileFactory.CreateLinkBoomerang(link.Center, link.Facing, link, link.Inventory.HasMagicBoomerang);
            projectiles.Add(boomerang);
            AudioManager.Instance.Play(Sound.ArrowBoomerang);
        }

        // Placed on the tile in front of Link; with no bombs left nothing is placed
        private void PlaceBomb()
        {
            if (!link.Inventory.TryUseBomb()) return;

            projectiles.Add(ProjectileFactory.CreateBomb(link.Position + link.Facing.ToVector() * Link.TileSize + BombTileOffset));
            AudioManager.Instance.Play(Sound.BombDrop);
        }
    }
}
