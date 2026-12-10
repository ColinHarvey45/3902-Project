using System;
using System.Collections.Generic;

namespace Player
{
    // What Link is carrying, shown in the HUD; items add to it when he picks them up
    internal sealed class PlayerInventory
    {
        // The HUD has room for two digits
        public const int MaxCount = 99;

        // As in the NES, he starts with no bombs, and finds them dropped by enemies
        private const int StartingBombs = 0;

        public int Rupees { get; private set; }
        public int Keys { get; private set; }
        public int Bombs { get; private set; } = StartingBombs;

        // The dungeon's map and compass, which the inventory screen shows once Link has found them
        public bool HasMap { get; private set; }
        public bool HasCompass { get; private set; }

        // The magic boomerang replaces his boomerang once he has found it
        public bool HasMagicBoomerang { get; private set; }

        // Picking up the dungeon's piece of the triforce wins the game
        public bool HasTriforce { get; private set; }

        // The item in his B slot, or null while it is empty, which it is until he finds something to use
        public SecondaryItem? EquippedItem { get; set; }

        // The items he can use that he has found, as in the NES: he can't use one, or choose it on the inventory
        // screen, until then
        private readonly HashSet<SecondaryItem> found = [];

        public bool HasFound(SecondaryItem item) => found.Contains(item);

        // As in the NES, the first item he finds goes straight into his empty B slot
        public void Find(SecondaryItem item)
        {
            found.Add(item);
            EquippedItem ??= item;
        }

        public void AddRupees(int amount)
        {
            Rupees = Math.Min(MaxCount, Rupees + amount);
        }

        public void AddKeys(int amount)
        {
            Keys = Math.Min(MaxCount, Keys + amount);
        }

        // Having bombs is finding them
        public void AddBombs(int amount)
        {
            Find(SecondaryItem.Bomb);
            Bombs = Math.Min(MaxCount, Bombs + amount);
        }

        public void CollectMap()
        {
            HasMap = true;
        }

        public void CollectCompass()
        {
            HasCompass = true;
        }

        public void CollectMagicBoomerang()
        {
            Find(SecondaryItem.Boomerang);
            HasMagicBoomerang = true;
        }

        public void CollectTriforce()
        {
            HasTriforce = true;
        }

        // Uses up a key if he has one, to open a locked door; false if he has none
        public bool TryUseKey()
        {
            if (Keys == 0)
                return false;

            Keys--;
            return true;
        }

        // Spends rupees if he has enough (each arrow costs one); false, spending none, if he hasn't
        public bool TrySpendRupees(int amount)
        {
            if (Rupees < amount)
                return false;

            Rupees -= amount;
            return true;
        }

        // Uses up a bomb if he has one; false if he has none left
        public bool TryUseBomb()
        {
            if (Bombs == 0)
                return false;

            Bombs--;
            return true;
        }
    }
}
