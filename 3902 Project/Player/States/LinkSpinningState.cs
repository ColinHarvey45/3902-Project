using Audio;
using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Sprites;
using System;

namespace Player.States
{
    // The spin attack: Link turns all the way round with his sword out, hitting everything around him (the swing
    // is one of his projectiles, see SpinSwing), and his sword sends a wave out the way he was facing when it began
    // (see SwordWave). He stays where he is, and ignores input, until it is over
    internal sealed class LinkSpinningState : ILinkState
    {
        private const float SpinDuration = 0.4f; // seconds

        // The way the sword points as he turns, which is clockwise on screen; he starts from the way he faces
        private static readonly Direction[] Clockwise = [Direction.Down, Direction.Left, Direction.Up, Direction.Right];

        private readonly Link link;
        private readonly int startIndex;
        private int quarter;
        private ISprite sprite;
        private float timer;

        public LinkSpinningState(Link link)
        {
            this.link = link;
            startIndex = Array.IndexOf(Clockwise, link.Facing);
            sprite = SpriteForQuarter(0);

            link.SpinSword(SpinDuration);
            link.FireSwordWave();
            AudioManager.Instance.Play(Sound.SwordSlash);
        }

        public void Move(Direction direction) { }

        public void Stop() { }

        public void SwordAttack() { }

        public void UseItem(SecondaryItem item) { }

        public void Update(GameTime gameTime)
        {
            timer += (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (timer >= SpinDuration)
            {
                link.State = new LinkStandingState(link);
                return;
            }

            // Every quarter of the spin the sword points the next way round
            int turned = (int)(timer / (SpinDuration / Clockwise.Length));
            if (turned != quarter)
            {
                quarter = turned;
                sprite = SpriteForQuarter(quarter);
            }

            sprite.Update(gameTime);
        }

        public void Draw(SpriteBatch spriteBatch, Color tint)
        {
            sprite.Draw(spriteBatch, link.Position, tint);
        }

        private ISprite SpriteForQuarter(int turned)
        {
            return LinkSpriteFactory.Instance.CreateSwordSprite(Clockwise[(startIndex + turned) % Clockwise.Length]);
        }
    }
}