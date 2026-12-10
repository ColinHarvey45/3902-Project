using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Player;

namespace Interfaces
{
    // Everything the player character can be told to do; commands and collisions only talk to Link through this
    internal interface IPlayer
    {

        public void Move(Direction direction);
        public void SwordAttack();

        // Called every frame the sword key is down: holding it after a swing charges the sword, and letting go
        // once it is charged is a spin attack
        public void HoldSword();

        public void UseItem(SecondaryItem item);
        public void TakeDamage();

        // While something has hold of him (a Wallmaster), he can't walk, swing his sword or use items
        public void OnGrabbed();
        public void OnReleased();

        // His hearts: how many he has, and the most he can have (he starts with 3 of 6).
        // A heart fills one back in; a heart container fills them all
        public int Health { get; }
        public int MaxHealth { get; }
        public void Heal(int amount);
        public void HealFully();

        // The rupees, keys and bombs he is carrying
        public PlayerInventory Inventory { get; }

        // He has found the magic boomerang: his boomerang is that from now on, and so are the Goriyas'
        public void CollectMagicBoomerang();

        // The item in his B slot, which is the one he uses with the B key; it is chosen on the inventory screen, and
        // is null until he has found an item to use
        public SecondaryItem? EquippedItem { get; set; }

        // His top-left corner on screen
        public Vector2 Position { get; }

        public ICollider Collider { get; }

        // Moves him straight away, e.g. back out of a wall he walked into
        public void Push(Vector2 offset);

        // Puts him somewhere else straight away, e.g. just inside the door of the room he has walked into
        public void PlaceAt(Vector2 position);

        public void Update(GameTime gameTime);
        public void Draw(SpriteBatch spriteBatch);

    }
}