using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Player.States
{
    // What Link's states share: he is drawn with the state's sprite, and any input a state doesn't handle is
    // ignored, as it is while he swings, charges or spins his sword, or is held by a Wallmaster
    internal abstract class LinkState : ILinkState
    {
        protected LinkState(Link link, ISprite sprite)
        {
            Link = link;
            Sprite = sprite;
        }

        protected Link Link { get; }
        protected ISprite Sprite { get; set; }

        public virtual void Move(Direction direction) { }

        public virtual void Stop() { }

        public virtual void SwordAttack() { }

        public virtual void UseItem(SecondaryItem item) { }

        public virtual void LetGo() { }

        public virtual void Update(GameTime gameTime) { }

        public virtual void Draw(SpriteBatch spriteBatch, Color tint)
        {
            Sprite.Draw(spriteBatch, Link.Position, tint);
        }
    }
}
