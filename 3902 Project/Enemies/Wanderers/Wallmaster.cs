using System;
using Enemies.States;
using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Movement;
using Player;
using Rooms;
using Sprites;

namespace Enemies.Wanderers
{
    // A hand that lives in the walls, as in the NES: the room looks empty until Link walks along a wall, when one
    // comes out of the wall a little ahead of him, creeps along it past where he is, and goes back in. Touching
    // Link doesn't hurt him: it catches him and drags him off towards the wall, and he is taken back to the
    // entrance of the dungeon (see RoomManager). Where its line in the room file puts it doesn't matter. Whether
    // it is hiding, creeping or carrying Link is decided by its state
    internal sealed class Wallmaster : DamageableEnemy, ILinkGrabber, ILinkWatcher, IHidingEnemy
    {
        // Three sword hits, as in the NES
        private const int WallmasterHealth = 3;

        // Its hitbox while it is out of the wall; in the wall it has none
        private readonly ICollider hitbox;

        private IEnemyState state;
        private Rectangle link;

        // It never wanders, but its movement still keeps it on the floor as it drags Link or is knocked back
        public Wallmaster(Vector2 startPosition)
            : base(startPosition, RandomMovement.FourDirections, DefaultDirectionChangeTime, DefaultHitbox)
        {
            Health = new EnemyHealth(WallmasterHealth);
            Sprite = EnemySpriteFactory.Instance.CreateWallmasterSprite();
            hitbox = Collider;
            GoBackIntoTheWall();
        }

        public bool IsHidden => state is WallmasterHidingState;
        public bool IsReadyToComeOut => state is WallmasterHidingState { IsDoneWaiting: true } && WallmasterRoute.WallBeside(link) != null;
        public bool IsHoldingLink => state is WallmasterCarryingState { IsHolding: true };
        public bool HasCarriedLinkOff => state is WallmasterCarryingState { IsHolding: true, IsTimeUp: true };

        public void Watch(Rectangle linkHitbox)
        {
            link = linkHitbox;
        }

        // Out of the wall beside Link, then along it and back in (see WallmasterRoute)
        public void ComeOut()
        {
            if (WallmasterRoute.WallBeside(link) is not Direction wall)
                return;

            Vector2[] route = WallmasterRoute.Plan(link, wall);
            Position = route[0];
            Collider = hitbox;
            UpdateCollider();
            state = new WallmasterCreepingState(this, route[1..]);
        }

        // Nothing can reach it in the wall. Killed while it is dragging Link (by a bomb he dropped, or an arrow
        // already flying), it lets go of him
        public override void TakeDamage(int damage, Vector2 hitFrom)
        {
            if (IsHidden)
                return;

            base.TakeDamage(damage, hitFrom);
            if (IsDead)
                LetGoOfLink();
        }

        // Link can't do anything while it holds him
        public void Grab(IPlayer player)
        {
            if (IsHoldingLink)
                return;

            player.OnGrabbed();
            state = new WallmasterCarryingState(this, player, TowardsNearestWall());
        }

        // Lets go of Link, if it has him, and goes back into the wall: he has been taken away, or has left the room
        public void Release()
        {
            LetGoOfLink();
            GoBackIntoTheWall();
        }

        private void LetGoOfLink()
        {
            if (state is WallmasterCarryingState carrying)
                carrying.LetGo();
        }

        protected override void UpdateBehavior(GameTime gameTime)
        {
            state.Update(gameTime);
        }

        // Called by its states as it creeps along the wall and drags Link
        public void MoveTo(Vector2 position, GameTime gameTime)
        {
            Position = position;
            UpdateCollider();
            Sprite.Update(gameTime);
        }

        public bool CanBeAt(Vector2 position) => Movement.Allows(position);

        // Called by the creeping state at the end of its path
        public void GoBackIntoTheWallAt(Vector2 position)
        {
            Position = position;
            GoBackIntoTheWall();
        }

        private void GoBackIntoTheWall()
        {
            Collider = null;
            state = new WallmasterHidingState();
        }

        // Straight out to whichever wall of the room is closest
        private Vector2 TowardsNearestWall()
        {
            Rectangle floor = RoomLayout.FloorBounds;
            Point middle = Collider.GetCollider().Center;
            int left = middle.X - floor.Left;
            int right = floor.Right - middle.X;
            int up = middle.Y - floor.Top;
            int down = floor.Bottom - middle.Y;
            int nearestAcross = Math.Min(left, right);
            int nearestUpOrDown = Math.Min(up, down);
            int nearest = Math.Min(nearestAcross, nearestUpOrDown);

            if (nearest == left) return -Vector2.UnitX;
            if (nearest == right) return Vector2.UnitX;
            return nearest == up ? -Vector2.UnitY : Vector2.UnitY;
        }

        // Walls don't stop it: it comes out of them. Dragging Link, it stops at a block
        public override void OnBlocked(Vector2 push)
        {
            if (!IsHoldingLink)
                return;

            Position += push;
            UpdateCollider();
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            if (!IsHidden)
                base.Draw(spriteBatch);
        }
    }
}
