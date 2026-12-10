using System.Collections.Generic;
using Enemies;
using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Rooms
{
    // The puffs of smoke a room's enemies, NPCs and fires appear from each time Link comes in. As in the NES, until
    // the smoke clears they wait unseen and nothing can touch the enemies or the Old Man (the fires are still solid)
    internal sealed class RoomAppearance
    {
        private readonly List<SpawnCloud> spawnClouds = [];

        public bool IsAppearing => spawnClouds.Count > 0;

        // Wallmasters hiding in the walls stay hidden
        public void Start(IEnumerable<IEnemy> enemies, IEnumerable<INpc> npcs, IEnumerable<IBlock> blocks)
        {
            spawnClouds.Clear();

            foreach (IEnemy enemy in enemies)
            {
                if (enemy is not IHidingEnemy { IsHidden: true } && enemy.Collider != null)
                    AppearAt(enemy.Collider);
            }

            foreach (INpc npc in npcs)
                AppearAt(npc.Collider);

            foreach (IBlock block in blocks)
            {
                if (block is IAppearsOnEntry)
                    AppearAt(block.Collider);
            }
        }

        // Anything still appearing starts again next time Link comes in
        public void Stop()
        {
            spawnClouds.Clear();
        }

        private void AppearAt(ICollider collider)
        {
            spawnClouds.Add(new SpawnCloud(collider.GetCollider().Center.ToVector2()));
        }

        // Once the smoke has cleared, the Old Man and his fires (appeared) are told so
        public void Update(GameTime gameTime, IEnumerable<IAppearsOnEntry> appeared)
        {
            foreach (SpawnCloud spawnCloud in spawnClouds)
                spawnCloud.Update(gameTime);

            spawnClouds.RemoveAll(spawnCloud => spawnCloud.IsFinished);
            if (IsAppearing)
                return;

            foreach (IAppearsOnEntry each in appeared)
                each.Appear();
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            foreach (SpawnCloud spawnCloud in spawnClouds)
                spawnCloud.Draw(spriteBatch);
        }
    }
}
