using System;
using System.Collections.Generic;
using System.Linq;
using Interfaces;
using Microsoft.Xna.Framework;
using Projectiles;
using Tests.Support.Probe;

namespace Tests.Support
{
    // One projectile, picked out of everything flying by its label (see Probe/Labels) and followed from then on: its
    // hitbox after every frame, and the frame it went (finished, caught, or cleared away with its room). The specs
    // about projectiles read them only through this, so they never name the game's projectile classes
    internal sealed class CollisionsFlight
    {
        private readonly TestGame game;
        private readonly IProjectile projectile;
        private readonly List<Rectangle> boxes = [];

        private CollisionsFlight(TestGame game, IProjectile projectile)
        {
            this.game = game;
            this.projectile = projectile;
            StartFrame = game.Frame;
            boxes.Add(BoxNow);
            game.AfterEachFrame(Record);
        }

        // The one with that label that was fired last, of those flying now
        public static CollisionsFlight Newest(TestGame game, string label)
        {
            ArgumentNullException.ThrowIfNull(game);

            IProjectile newest = game.Projectiles.LastOrDefault(each => Labels.Of(each) == label)
                ?? throw new InvalidOperationException($"No {label} is flying");
            return new CollisionsFlight(game, newest);
        }

        // Every one with that label flying now, in the order they were fired
        public static IReadOnlyList<CollisionsFlight> All(TestGame game, string label)
        {
            ArgumentNullException.ThrowIfNull(game);

            return game.Projectiles.Where(each => Labels.Of(each) == label)
                .Select(each => new CollisionsFlight(game, each))
                .ToList();
        }

        public bool IsLinks => projectile.Owner == ProjectileOwner.Link;
        public bool IsFlying => game.Projectiles.Contains(projectile);

        // A bomb's is there only once it has gone off
        public bool HasHitbox => projectile.Collider != null;

        // The frame it was picked out on, and the frame it went on (null while it is still flying)
        public int StartFrame { get; }
        public int? GoneOnFrame { get; private set; }

        // Its hitbox when it was picked out, then after each frame while it was still flying; empty for a bomb whose
        // fuse is burning
        public IReadOnlyList<Rectangle> Boxes => boxes;
        public Rectangle FirstBox => boxes[0];
        public Rectangle LastBox => boxes[^1];

        // The frame its hitbox first appeared on (a bomb going off), or null if it hasn't
        public int? FirstFrameWithHitbox
        {
            get
            {
                int index = boxes.FindIndex(box => !box.IsEmpty);
                return index < 0 ? null : StartFrame + index;
            }
        }

        // Runs frames until it has gone; throws if it is still flying after mostFrames
        public CollisionsFlight FollowUntilGone(int mostFrames)
        {
            game.StepUntil(() => !IsFlying, mostFrames);
            return this;
        }

        private Rectangle BoxNow => projectile.Collider?.GetCollider() ?? Rectangle.Empty;

        private void Record()
        {
            if (GoneOnFrame != null)
                return;

            if (IsFlying)
                boxes.Add(BoxNow);
            else
                GoneOnFrame = game.Frame;
        }
    }
}
