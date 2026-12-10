using Enemies.States;
using Interfaces;
using Microsoft.Xna.Framework;
using Movement;

namespace Enemies.Hoppers
{
    // Enemies like Gel and Zol that move in quick hops with short rests in between,
    // instead of walking steadily. Whether it is hopping or resting is decided by its state
    internal abstract class HoppingEnemy : WanderingEnemy
    {
        private IEnemyState state;

        public HopStyle Hops { get; }

        // How many frames it has been resting for; 0 while it hops
        protected int FramesRested { get; private set; }

        // A tile big, with the usual hitbox in the middle of it, like the Zol
        protected HoppingEnemy(Vector2 startPosition, HopStyle hops)
            : this(startPosition, hops, DefaultHitbox)
        {
        }

        protected HoppingEnemy(Vector2 startPosition, HopStyle hops, Rectangle hitbox)
            : base(startPosition, RandomMovement.FourDirections, DefaultDirectionChangeTime, hitbox)
        {
            Movement.Speed = hops.Speed;
            Hops = hops;
            state = new HopperHoppingState(this);
        }

        public void ChangeState(IEnemyState newState)
        {
            state = newState;
        }

        protected override void UpdateBehavior(GameTime gameTime)
        {
            state.Update(gameTime);
            UpdateCollider();

            // Gel and Zol keep wobbling even while they rest
            Sprite.Update(gameTime);
        }

        // Called by the hopping state when a hop begins
        public void StartHop()
        {
            FramesRested = 0;
            Movement.TurnRandomly();
        }

        // Called by the hopping state every frame of a hop
        public void HopForward()
        {
            Position = Movement.Step(Position);
        }

        // Called by the resting state every frame of a rest
        public void Rest()
        {
            FramesRested++;
        }
    }
}
