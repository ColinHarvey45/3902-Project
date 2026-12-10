using Sprites;

namespace Player.States
{
    // Caught by a Wallmaster: as in the NES, he can't walk, swing his sword or use items until it lets go of him.
    // He stays facing the way he was, and is moved only by whatever is holding him
    internal sealed class LinkHeldState(Link link)
        : LinkState(link, LinkSpriteFactory.Instance.CreateStandingSprite(link.Facing))
    {
        public override void LetGo()
        {
            Link.State = new LinkStandingState(Link);
        }
    }
}
