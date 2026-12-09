using Enemies.States;
using Interfaces;
using Microsoft.Xna.Framework;
using Movement;
using Enemies;

namespace Enemies.Hoppers
{
    // Enemies like Gel and Zol that move in quick hops with short rests in between,
    // instead of walking steadily. Whether it is hopping or resting is decided by its state
    internal abstract class HoppingEnemy : WanderingEnemy
    {
        private IEnemyState state;

        // How long one hop lasts, in seconds
        public float HopTime { get; }

        // Each rest lasts a random time between these, in seconds
        public float ShortestRest { get; }
        public float LongestRest { get; }

        // How many frames it has been resting for; 0 while it hops
        protected int FramesRested { get; private set; }

        protected HoppingEnemy(Vector2 startPosition, float hopSpeed, float hopTime, float shortestRest, float longestRest,
            int colliderWidth = DefaultColliderSize,
            int colliderHeight = DefaultColliderSize,
            Point colliderOffset = default)
            : base(startPosition, RandomMovement.FourDirections, DefaultDirectionChangeTime,
                colliderWidth, colliderHeight, colliderOffset)
        {
            Movement.Speed = hopSpeed;
            HopTime = hopTime;
            ShortestRest = shortestRest;
            LongestRest = longestRest;
            state = new HopperHoppingState(this);
        }

        public void ChangeState(IEnemyState newState)
        {
            state = newState;
        }

        protected override void UpdateBehavior(GameTime gameTime)
        {
            state.Update(gameTime);

            // Hopper states change Position directly, so synchronize after the state update.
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
