using Sprites;

namespace Player.States
{
    internal sealed class LinkStandingState(Link link)
        : LinkState(link, LinkSpriteFactory.Instance.CreateStandingSprite(link.Facing))
    {
        public override void Move(Direction direction)
        {
            Link.Facing = direction;
            Link.State = new LinkWalkingState(Link);
        }

        public override void SwordAttack()
        {
            Link.State = new LinkAttackingState(Link);
        }

        public override void UseItem(SecondaryItem item)
        {
            Link.SpawnProjectile(item);
        }
    }
}
