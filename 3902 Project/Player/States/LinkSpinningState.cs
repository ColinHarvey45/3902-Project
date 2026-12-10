using Audio;
using Interfaces;
using Microsoft.Xna.Framework;
using Sprites;
using System;

namespace Player.States
{
    // The spin attack: Link turns all the way round with his sword out, hitting everything around him (the swing
    // is one of his projectiles, see SpinSwing), and his sword sends a wave out the way he was facing when it began
    // (see SwordWave). He stays where he is, and ignores input, until it is over
    internal sealed class LinkSpinningState : LinkState
    {
        private const float SpinDuration = 0.4f; // seconds

        // The way the sword points as he turns, which is clockwise on screen; he starts from the way he faces
        private static readonly Direction[] Clockwise = [Direction.Down, Direction.Left, Direction.Up, Direction.Right];

        // Seconds the sword points each way
        private static readonly float QuarterTime = SpinDuration / Clockwise.Length;

        private readonly int startIndex;
        private int quarter;
        private float timer;

        public LinkSpinningState(Link link)
            : base(link, LinkSpriteFactory.Instance.CreateSwordSprite(link.Facing))
        {
            startIndex = Array.IndexOf(Clockwise, link.Facing);

            link.SpinSword(SpinDuration);
            link.FireSwordWave();
            AudioManager.Instance.Play(Sound.SwordSlash);
        }

        public override void Update(GameTime gameTime)
        {
            timer += (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (timer >= SpinDuration)
            {
                Link.State = new LinkStandingState(Link);
                return;
            }

            // Every quarter of the spin the sword points the next way round
            int quartersTurned = (int)(timer / QuarterTime);
            if (quartersTurned != quarter)
            {
                quarter = quartersTurned;
                Sprite = SpriteForQuarter(quarter);
            }

            Sprite.Update(gameTime);
        }

        private ISprite SpriteForQuarter(int turned)
        {
            return LinkSpriteFactory.Instance.CreateSwordSprite(Clockwise[(startIndex + turned) % Clockwise.Length]);
        }
    }
}
