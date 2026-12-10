using System.Collections.Generic;
using Audio;
using Interfaces;
using Microsoft.Xna.Framework;
using Rooms;
using Sprites;
using Enemies;

namespace Enemies.Hoppers
{
    // Like a Gel but bigger and slower: creeps about a tile at a time with longer pauses.
    // A blow that doesn't kill it outright (the sword's) splits it into two Gels, as in the NES
    internal sealed class Zol : HoppingEnemy, ISplittingEnemy
    {
        private const float ZolHopSpeed = 1f; // pixels per frame
        private const float ZolHopTime = 1f; // seconds
        private const float ZolShortestRest = 0.75f; // seconds
        private const float ZolLongestRest = 1.5f; // seconds
        private const int ZolHealth = 2;
        private static readonly HopStyle ZolHops = new(ZolHopSpeed, ZolHopTime, ZolShortestRest, ZolLongestRest);

        // The Gels land side by side, a quarter of a tile either side of where it was. One that would land off the
        // floor (out in a doorway, where it couldn't move) lands where the Zol was instead, and one that lands on a
        // block is pushed off it before it is ever drawn, as anything is (see MovementCollisions)
        private static readonly Vector2 GelSpacing = new(RoomLayout.TileSize / 4f, 0);

        public Zol(Vector2 startPosition)
            : base(startPosition, ZolHops)
        {
            Health = new EnemyHealth(ZolHealth);
            Sprite = EnemySpriteFactory.Instance.CreateZolSprite();
        }

        public IReadOnlyList<IEnemy> Pieces { get; private set; } = [];

        public override void TakeDamage(int damage, Vector2 hitFrom)
        {
            if (IsDead || IsInvincible || damage >= Health.HitPoints)
            {
                base.TakeDamage(damage, hitFrom);
                return;
            }

            Pieces = [new Gel(GelLanding(-GelSpacing), fromSplit: true), new Gel(GelLanding(GelSpacing), fromSplit: true)];
            Health.Vanish();
            AudioManager.Instance.Play(Sound.EnemyHit);
        }

        private Vector2 GelLanding(Vector2 offset)
        {
            return Movement.Allows(Position + offset) ? Position + offset : Position;
        }
    }
}
