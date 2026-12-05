using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Sprites;
using System;

namespace Player.States
{
    // Link keeps his sword out while the sword key stays down after a swing. Once he has held it long enough he
    // flashes, and letting go then is a spin attack (see LinkSpinningState); letting go too soon just puts the
    // sword away. He stays where he is while he charges
    internal sealed class LinkChargingState : ILinkState
    {
        private const float ChargeTime = 0.7f; // seconds the key must be held for the spin
        private const float FlashInterval = 0.08f; // seconds between flashes once he is charged
        private static readonly Color ChargedTint = Color.LightSkyBlue;

        private readonly Link link;
        private readonly ISprite sprite;
        private float timer;

        public LinkChargingState(Link link)
        {
            this.link = link;
            sprite = LinkSpriteFactory.Instance.CreateSwordSprite(link.Facing);

            // The sword sprite is a swing; he holds it at the end of it, so it is played through at once
            GameTime skipAFrame = new(TimeSpan.Zero, TimeSpan.FromSeconds(1));
            while (!sprite.IsFinished)
                sprite.Update(skipAFrame);
        }

        private bool IsCharged => timer >= ChargeTime;

        public void Move(Direction direction) { }

        public void Stop() { }

        public void SwordAttack() { }

        public void UseItem(SecondaryItem item) { }

        public void Update(GameTime gameTime)
        {
            timer += (float)gameTime.ElapsedGameTime.TotalSeconds;

            // Still holding the key: keep charging
            if (link.IsSwordHeld)
                return;

            link.State = IsCharged ? new LinkSpinningState(link) : new LinkStandingState(link);
        }

        // If he is flashing from a hit, that colour wins
        public void Draw(SpriteBatch spriteBatch, Color tint)
        {
            bool flashing = IsCharged && (int)(timer / FlashInterval) % 2 == 1;
            sprite.Draw(spriteBatch, link.Position, tint == Color.White && flashing ? ChargedTint : tint);
        }
    }
}