using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Player.States;
using Projectiles;
using Sprites;
using Colliders;
using System;
using CSE_3902_Project;

namespace Player
{
    // Link's own data (where he is, which way he faces, his hearts). What he does with input is decided by his
    // current State, whether he is hurt by his HealthState, and the rules for his items by LinkItemUser
    internal sealed class Link : IPlayer, IBoomerangThrower
    {
        private const float MoveSpeed = GameSettings.LinkWalkSpeed;
        private const float KnockbackDistance = 4f; // pixels he is pushed back when hurt
        private const float TileSize = 16 * Sprite.Scale; // pixels
        private const int StartingHealth = 3;

        private readonly ProjectileManager projectiles;
        private readonly LinkItemUser items;
        private Direction? requestedDirection;
        private bool swordHeldRequested;

        public Vector2 Position { get; private set; }

        // The middle of Link, who is one tile big; arrows and his boomerang start here
        public Vector2 Center => Position + new Vector2(TileSize / 2);

        // True for a frame in which the sword key is down; his states use it to charge the sword and to see it let go of
        public bool IsSwordHeld { get; private set; }

        public Direction Facing { get; set; } = Direction.Down;
        public ILinkState State { get; set; }
        public ILinkHealthState HealthState { get; set; }
        public ICollider Collider { get; set; }

        // He starts with 3 of the 6 hearts the HUD shows. Each hit takes one away, and each heart he picks up fills
        // one back in, up to all 6
        public int Health { get; private set; } = StartingHealth;
        public int MaxHealth => GameSettings.MostHearts;

        public PlayerInventory Inventory { get; } = new();

        // His B slot starts empty and takes the first item he finds (see PlayerInventory)
        public SecondaryItem? EquippedItem { get => Inventory.EquippedItem; set => Inventory.EquippedItem = value; }

        private const int ColliderWidth = (int)(12 * Sprite.Scale);
        private const int ColliderHeight = (int)(12 * Sprite.Scale);
        private static readonly Point ColliderOffset = new(
            (int)(2 * Sprite.Scale), (int)(2 * Sprite.Scale));

        // What Link fires goes into projectiles, along with everything else flying around the room
        public Link(Vector2 startPosition, ProjectileManager projectiles)
        {
            Position = startPosition;
            this.projectiles = projectiles;
            items = new LinkItemUser(this, projectiles);

            State = new LinkStandingState(this);
            HealthState = new LinkHealthyState(this);
            this.Collider = new BoxCollider(
                new Rectangle((int)startPosition.X, (int)startPosition.Y, ColliderWidth, ColliderHeight),
                ColliderOffset);
        }

        // Link only walks in four directions, so if several are held the first one asked for wins
        public void Move(Direction direction)
        {
            requestedDirection ??= direction;
        }

        public void SwordAttack()
        {
            State.SwordAttack();
        }

        // Asked every frame the sword key is down, like Move; his states look at IsSwordHeld to charge the sword
        public void HoldSword()
        {
            swordHeldRequested = true;
        }

        public void UseItem(SecondaryItem item)
        {
            State.UseItem(item);
        }

        public void TakeDamage()
        {
            HealthState.TakeDamage();
        }

        // Caught by a Wallmaster, he can do nothing until it lets go of him
        public void OnGrabbed()
        {
            State = new LinkHeldState(this);
        }

        public void OnReleased()
        {
            State.LetGo();
        }

        // Called by the healthy state when Link is hurt; he can't go below no hearts
        public void LoseHealth(int amount)
        {
            Health = Math.Max(0, Health - amount);
        }

        public void Heal(int amount)
        {
            Health = Math.Min(MaxHealth, Health + amount);
        }

        public void HealFully()
        {
            Health = MaxHealth;
        }

        // The Goriyas find out through projectiles, which they share with Link
        public void CollectMagicBoomerang()
        {
            Inventory.CollectMagicBoomerang();
            projectiles.MakeBoomerangsMagic();
        }

        public void Update(GameTime gameTime)
        {
            items.Update(gameTime);

            if (requestedDirection is Direction direction)
                State.Move(direction);
            else
                State.Stop();
            requestedDirection = null;

            IsSwordHeld = swordHeldRequested;
            swordHeldRequested = false;

            State.Update(gameTime);
            HealthState.Update(gameTime);
            Collider.Update(Position);
        }

        // Moves Link straight away: knocked back when hurt, or pushed back out of a wall or block
        public void Push(Vector2 offset)
        {
            Position += offset;
            Collider.Update(Position);
        }

        public void PlaceAt(Vector2 position)
        {
            Push(position - Position);
        }

        // Called by the healthy state when Link is hurt: he is pushed back a little, opposite the way he faces
        public void KnockBack()
        {
            Push(-Facing.ToVector() * KnockbackDistance);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            State.Draw(spriteBatch, HealthState.Tint);
        }

        // Called by the walking state once per frame
        public void StepForward()
        {
            Position += Facing.ToVector() * MoveSpeed;
        }

        // Called by the attacking state: the swing lasts duration seconds
        public void SwingSword(float duration)
        {
            projectiles.Add(ProjectileFactory.CreateSwordSwing(Position, Center, Facing, duration));
        }

        // Called by the spinning state as the spin starts: his sword sends a wave out the way he is facing, from just in
        // front of him
        public void FireSwordWave()
        {
            projectiles.Add(ProjectileFactory.CreateSwordWave(Center + Facing.ToVector() * TileSize, Facing));
        }

        // Called by the spinning state: the spin lasts duration seconds and hits everything round him, wherever he is
        public void SpinSword(float duration)
        {
            projectiles.Add(ProjectileFactory.CreateSpinSwing(() => Center, duration));
        }

        // Called by the states that let Link use an item right now
        public void SpawnProjectile(SecondaryItem item)
        {
            items.Use(item);
        }
    }
}