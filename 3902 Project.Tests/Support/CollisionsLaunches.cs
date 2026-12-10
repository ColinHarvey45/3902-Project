using System;
using System.Collections.Generic;
using System.Linq;
using Interfaces;
using Tests.Support.Probe;

namespace Tests.Support
{
    // Watches for projectiles with one label (see Probe/Labels) appearing, from the moment it is made: the frame
    // each new one was first seen flying on, one entry each, so a volley of three is three entries on one frame
    internal sealed class CollisionsLaunches
    {
        private readonly TestGame game;
        private readonly string label;
        private readonly HashSet<IProjectile> seen = [];
        private readonly List<int> frames = [];

        private CollisionsLaunches(TestGame game, string label)
        {
            this.game = game;
            this.label = label;
            seen.UnionWith(Flying());
            game.AfterEachFrame(Record);
        }

        // Those flying already don't count
        public static CollisionsLaunches Watch(TestGame game, string label)
        {
            ArgumentNullException.ThrowIfNull(game);

            return new CollisionsLaunches(game, label);
        }

        public IReadOnlyList<int> Frames => frames;

        private IEnumerable<IProjectile> Flying()
        {
            return game.Projectiles.Where(each => Labels.Of(each) == label);
        }

        private void Record()
        {
            foreach (IProjectile projectile in Flying())
            {
                if (seen.Add(projectile))
                    frames.Add(game.Frame);
            }
        }
    }
}
