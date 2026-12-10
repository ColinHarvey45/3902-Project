using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Sprites;

namespace Player.States
{
    // Link keeps his sword out while the sword key stays down after a swing. Once he has held it long enough he
    // flashes, and letting go then is a spin attack (see LinkSpinningState); letting go too soon just puts the
    // sword away. He stays where he is while he charges
    internal sealed class LinkChargingState(Link link)
        : LinkState(link, LinkSpriteFactory.Instance.CreateHeldSwordSprite(link.Facing))
    {
        private const float ChargeTime = 0.7f; // seconds the key must be held for the spin
        private const float FlashInterval = 0.08f; // seconds between flashes once he is charged
        private static readonly Color ChargedTint = Color.LightSkyBlue;

        private float timer;

        private bool IsCharged => timer >= ChargeTime;

        // Once charged he shows the charged colour every other flash
        private bool IsShowingChargedTint => IsCharged && (int)(timer / FlashInterval) % 2 == 1;

        public override void Update(GameTime gameTime)
        {
            timer += (float)gameTime.ElapsedGameTime.TotalSeconds;

            // Still holding the key: keep charging
            if (Link.IsSwordHeld)
                return;

            Link.State = IsCharged ? new LinkSpinningState(Link) : new LinkStandingState(Link);
        }

        // If he is flashing from a hit, that colour wins
        public override void Draw(SpriteBatch spriteBatch, Color tint)
        {
            bool isHurtFlashing = tint != Color.White;
            Color shown = !isHurtFlashing && IsShowingChargedTint ? ChargedTint : tint;
            Sprite.Draw(spriteBatch, Link.Position, shown);
        }
    }
}
