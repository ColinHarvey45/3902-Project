using System;
using System.Collections.Generic;
using Audio;
using Enemies;
using Interfaces;
using Items;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Rooms
{
    // What a room's enemies leave behind: the bursts of light where they die, the items they drop, and the rewards
    // that appear once they are all dead. nearestClearSpot finds clear floor in the room (see Room.NearestClearSpot)
    internal sealed class RoomDrops(Func<Vector2, Point, Vector2> nearestClearSpot)
    {
        private readonly List<DeathPuff> deathPuffs = [];

        // Items that appear once the room is cleared, like most of the keys in the NES
        private readonly List<IItem> rewards = [];

        // Items enemies are carrying, like the Stalfos with a key in the NES: not drawn, so the enemy looks like any
        // other, but kept on it and dropped where it dies
        private readonly Dictionary<IEnemy, IItem> carriedItems = [];

        public void AddReward(IItem item)
        {
            rewards.Add(item);
        }

        public void GiveItemTo(IEnemy enemy, IItem item)
        {
            carriedItems[enemy] = item;
        }

        // A burst of light where enemy died, and whatever it was carrying, or sometimes an item (see ItemDrops), on
        // the nearest clear floor
        public void LeaveBehind(IEnemy enemy)
        {
            Vector2 middle = enemy.Collider.GetCollider().Center.ToVector2();
            IItem drop = carriedItems.Remove(enemy, out IItem carried) ? carried : ItemDrops.Roll(middle);
            if (drop != null)
                PutOnClearFloor(drop, middle);

            deathPuffs.Add(new DeathPuff(middle, drop));
        }

        public void MoveCarriedItems()
        {
            foreach ((IEnemy enemy, IItem item) in carriedItems)
            {
                if (enemy.Collider != null)
                    item.CenterOn(enemy.Collider.GetCollider().Center.ToVector2());
            }
        }

        // Once a burst has gone, whatever the enemy dropped is left lying in items. Once the last enemy's burst has
        // gone from a cleared room, the rewards appear there too
        public void Update(GameTime gameTime, List<IItem> items, bool roomIsCleared)
        {
            foreach (DeathPuff deathPuff in deathPuffs)
            {
                deathPuff.Update(gameTime);

                if (deathPuff.IsFinished && deathPuff.Drop != null)
                    items.Add(deathPuff.Drop);
            }

            deathPuffs.RemoveAll(deathPuff => deathPuff.IsFinished);

            if (rewards.Count > 0 && roomIsCleared && deathPuffs.Count == 0)
                GiveRewards(items);
        }

        // With the NES's chime, on clear floor even if the room file put one over a block
        private void GiveRewards(List<IItem> items)
        {
            foreach (IItem reward in rewards)
                PutOnClearFloor(reward, reward.Collider.GetCollider().Center.ToVector2());

            items.AddRange(rewards);
            rewards.Clear();
            AudioManager.Instance.Play(Sound.KeyAppear);
        }

        private void PutOnClearFloor(IItem item, Vector2 middle)
        {
            item.CenterOn(nearestClearSpot(middle, item.Collider.GetCollider().Size));
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            foreach (DeathPuff deathPuff in deathPuffs)
                deathPuff.Draw(spriteBatch);
        }
    }
}
