using Microsoft.Xna.Framework;
using Sprites;

namespace Player.States
{
    internal sealed class LinkWalkingState(Link link)
        : LinkState(link, LinkSpriteFactory.Instance.CreateWalkingSprite(link.Facing))
    {
        public override void Move(Direction direction)
        {
            if (direction == Link.Facing) return;

            // Turning restarts the walk animation facing the new way
            Link.Facing = direction;
            Link.State = new LinkWalkingState(Link);
        }

        public override void Stop()
        {
            Link.State = new LinkStandingState(Link);
        }

        public override void SwordAttack()
        {
            Link.State = new LinkAttackingState(Link);
        }

        public override void UseItem(SecondaryItem item)
        {
            Link.SpawnProjectile(item);
        }

        public override void Update(GameTime gameTime)
        {
            Link.StepForward();
            Sprite.Update(gameTime);
        }
    }
}
