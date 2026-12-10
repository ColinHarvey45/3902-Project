using Audio;
using Microsoft.Xna.Framework;
using Sprites;

namespace Player.States
{
    // Link stands still and ignores input until his sword swing finishes. The swing itself is one of his
    // projectiles, which hits whatever is in front of him for as long as the swing lasts (see SwordSwing)
    internal sealed class LinkAttackingState : LinkState
    {
        private const float AttackDuration = 0.2f; // seconds

        private float timer;

        public LinkAttackingState(Link link)
            : base(link, LinkSpriteFactory.Instance.CreateSwordSprite(link.Facing))
        {
            link.SwingSword(AttackDuration);
            AudioManager.Instance.Play(Sound.SwordSlash);
        }

        public override void Update(GameTime gameTime)
        {
            timer += (float)gameTime.ElapsedGameTime.TotalSeconds;

            Sprite.Update(gameTime);

            // Still holding the sword key when the swing ends: he keeps the sword out to charge it
            if (timer >= AttackDuration)
                Link.State = Link.IsSwordHeld ? new LinkChargingState(Link) : new LinkStandingState(Link);
        }
    }
}
