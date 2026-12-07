using Audio;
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
    // Link's own data (where he is, which way he faces, the boomerang he has out). What he does with
    // input is decided by his current State, and whether he is hurt by his HealthState
    internal sealed class Link : IPlayer, IBoomerangThrower
    {
        private const float MoveSpeed = GameSettings.LinkWalkSpeed;
        private const float KnockbackDistance = 4f; // pixels he is pushed back when hurt
        private const float TileSize = 16 * Sprite.Scale;
        private const int StartingHealth = 3;
        private const int MostHearts = 16; // all the HUD has room to show
        private static readonly Vector2 BombTileOffset = new(16, 4); // centres the 8x14 bomb inside its tile

        private readonly ProjectileManager projectiles;
        private Direction? requestedDirection;
        private bool swordHeldRequested;

        // Seconds until he can fire another arrow
        private const float ArrowCooldown = 0.5f;
        private float arrowCooldownLeft;

        // His boomerang, while it is out; he can't throw another until it is back
        private IProjectile boomerang;

        public Vector2 Position { get; private set; }

        // The middle of Link, who is one tile big; arrows and his boomerang start here
        public Vector2 Center => Position + new Vector2(TileSize / 2);

        // True for a frame in which the sword key is down; his states use it to charge the sword and to see it let go of
        public bool IsSwordHeld { get; private set; }

        public Direction Facing { get; set; } = Direction.Down;
        public ILinkState State { get; set; }
        public ILinkHealthState HealthState { get; set; }
        public ICollider Collider { get; set; }

        // He starts with 3 hearts, and each hit takes one away
        public int Health { get; private set; } = StartingHealth;
        public int MaxHealth { get; private set; } = StartingHealth;

        public PlayerInventory Inventory { get; } = new();

        // He starts with bombs in his B slot
        public SecondaryItem EquippedItem { get; set; } = SecondaryItem.Bomb;

        private const int ColliderWidth = (int)(12 * Sprite.Scale);
        private const int ColliderHeight = (int)(12 * Sprite.Scale);
        private static readonly Point ColliderOffset = new(
            (int)(2 * Sprite.Scale), (int)(2 * Sprite.Scale));

        // What Link fires goes into projectiles, along with everything else flying around the room
        public Link(Vector2 startPosition, ProjectileManager projectiles)
        {
            Position = startPosition;
            this.projectiles = projectiles;

            State = new LinkStandingState(this);
            HealthState = new LinkHealthyState(this);
            // Initialize collider sized to Link's sprite (one tile)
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
            if (State is LinkHeldState)
                State = new LinkStandingState(this);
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

        public void IncreaseMaxHealth()
        {
            MaxHealth = Math.Min(MostHearts, MaxHealth + 1);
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
            arrowCooldownLeft = Math.Max(0f, arrowCooldownLeft - (float)gameTime.ElapsedGameTime.TotalSeconds);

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

        // Called by the spinning state: the spin lasts duration seconds and hits everything round him
        public void SpinSword(float duration)
        {
            projectiles.Add(ProjectileFactory.CreateSpinSwing(Center, duration));
        }

        // Called by the states that let Link use an item right now
        public void SpawnProjectile(SecondaryItem item)
        {
            switch (item)
            {
                case SecondaryItem.Arrow:
                    // Another arrow can't be fired until the cooldown from the last one is over
                    if (arrowCooldownLeft > 0) return;

                    arrowCooldownLeft = ArrowCooldown;
                    projectiles.Add(ProjectileFactory.CreateArrow(Center, Facing));
                    AudioManager.Instance.Play(Sound.ArrowBoomerang);
                    break;

                case SecondaryItem.Boomerang:
                    // Only one boomerang can be out at a time; Link can throw again once it is caught
                    // (or cleared away when he leaves the room)
                    if (projectiles.Contains(boomerang)) return;

                    boomerang = ProjectileFactory.CreateLinkBoomerang(Center, Facing, this, Inventory.HasMagicBoomerang);
                    projectiles.Add(boomerang);
                    AudioManager.Instance.Play(Sound.ArrowBoomerang);
                    break;

                case SecondaryItem.Bomb:
                    // Placed on the tile in front of Link; each one uses up a bomb, and with none left nothing is placed
                    if (!Inventory.TryUseBomb()) return;

                    projectiles.Add(ProjectileFactory.CreateBomb(Position + Facing.ToVector() * TileSize + BombTileOffset));
                    AudioManager.Instance.Play(Sound.BombDrop);
                    break;
            }
        }
    }
}