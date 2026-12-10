using Microsoft.Xna.Framework;
using Movement;

namespace Enemies
{
    // Shared behaviour for enemies that wander: walk in a straight line, pick a new random
    // direction every couple of seconds, and turn around instead of leaving the room's floor
    internal abstract class WanderingEnemy : DamageableEnemy
    {
        protected Vector2 CurrentDirection => Movement.Direction;

        protected WanderingEnemy(Vector2 startPosition)
            : this(startPosition, RandomMovement.FourDirections, DefaultDirectionChangeTime)
        {
        }

        protected WanderingEnemy(Vector2 startPosition, Vector2[] directions, float directionChangeTime)
            : this(startPosition, directions, directionChangeTime, DefaultHitbox)
        {
        }

        protected WanderingEnemy(Vector2 startPosition, Vector2[] directions, float directionChangeTime, Rectangle hitbox)
            : base(startPosition, directions, directionChangeTime, hitbox)
        {
        }

        // Walks around at random unless overridden
        protected override void UpdateBehavior(GameTime gameTime)
        {
            Wander(gameTime);
            this.Collider.Update(Position);
        }

        protected void Wander(GameTime gameTime)
        {
            Vector2 oldDirection = CurrentDirection;
            Position = Movement.Wander(gameTime, Position);

            if (CurrentDirection != oldDirection)
                OnDirectionChanged();

            Sprite.Update(gameTime);
        }

        // Walked into a wall or a solid block: step back out, and head off a new way
        public override void OnBlocked(Vector2 push)
        {
            base.OnBlocked(push);

            Vector2 oldDirection = CurrentDirection;
            Movement.TurnRandomly();
            if (CurrentDirection != oldDirection)
                OnDirectionChanged();
        }

        // Lets an enemy react when it turns (on its timer or at the edge of the floor),
        // e.g. by switching to a sprite facing the new way
        protected virtual void OnDirectionChanged() { }
    }
}
