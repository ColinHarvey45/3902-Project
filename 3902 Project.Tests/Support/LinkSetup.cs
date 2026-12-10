using Player;
using Rooms;

namespace Tests.Support
{
    // Puts Link where a spec wants him, facing the way it wants, carrying what it wants, all through the game's own
    // public methods (none of them runs a frame)
    internal static class LinkSetup
    {
        // More than any spec fires arrows, a rupee each
        private const int ArrowMoney = 20;

        // His top-left corner on the top-left corner of that floor tile: columns 0-11 from the left, rows 0-6 from the
        // top, halves allowed, as in the room files
        public static TestGame PutLinkAt(this TestGame game, float column, float row)
        {
            game.Link.PlaceAt(RoomLayout.TilePosition(column, row));
            return game;
        }

        public static TestGame Face(this TestGame game, Direction direction)
        {
            game.LinkBody.Facing = direction;
            return game;
        }

        // Straight to that many hearts, with no flash, knockback or sound
        public static TestGame SetHearts(this TestGame game, int hearts)
        {
            int change = hearts - game.Link.Health;
            if (change >= 0)
                game.Link.Heal(change);
            else
                game.LinkBody.LoseHealth(-change);

            return game;
        }

        public static TestGame GiveKeys(this TestGame game, int count)
        {
            game.Link.Inventory.AddKeys(count);
            return game;
        }

        public static TestGame GiveBombs(this TestGame game, int count)
        {
            game.Link.Inventory.AddBombs(count);
            return game;
        }

        public static TestGame GiveRupees(this TestGame game, int count)
        {
            game.Link.Inventory.AddRupees(count);
            return game;
        }

        // His boomerang becomes the magic one, and so do the Goriyas', as when he picks it up
        public static TestGame GiveMagicBoomerang(this TestGame game)
        {
            game.Link.CollectMagicBoomerang();
            return game;
        }

        // As though he had picked up the bow (which goes into his B slot if it is empty), with rupees to pay for the
        // arrows a spec fires
        public static TestGame GiveBow(this TestGame game)
        {
            game.Link.Inventory.Find(SecondaryItem.Arrow);
            return game.GiveRupees(ArrowMoney);
        }

        // As though he had picked up the boomerang (which goes into his B slot if it is empty)
        public static TestGame GiveBoomerang(this TestGame game)
        {
            game.Link.Inventory.Find(SecondaryItem.Boomerang);
            return game;
        }

        // Into his B slot, as the inventory screen does
        public static TestGame Equip(this TestGame game, SecondaryItem item)
        {
            game.Link.EquippedItem = item;
            return game;
        }
    }
}
