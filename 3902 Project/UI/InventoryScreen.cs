using System.Collections.Generic;
using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Player;
using Rooms;
using Sprites;

namespace UI
{
    // The inventory screen, laid out like the NES's pause screen: the items Link has found on top, the dungeon map
    // as far as he has explored it under that, and the HUD at the bottom. The highlight (four blue corners round
    // an item) shows which item the selection is on.
    // Everything is laid out in sheet pixels, like the pictures it is drawn on, and scaled up when drawn
    internal sealed class InventoryScreen(IPlayer link, RoomManager rooms, Hud hud, InventorySelection selection)
    {
        private const int Scale = (int)Sprite.Scale;

        // Each of the two panels is 256 x 88 sheet pixels, which puts the HUD 176 pixels down. These are on screen
        private const int PanelHeight = 88;
        private static readonly Vector2 InventoryPanelAt = Vector2.Zero;
        private static readonly Vector2 MapPanelAt = new(0, PanelHeight * Scale);
        private static readonly Vector2 HudAt = new(0, 2 * PanelHeight * Scale);

        // On the inventory panel: the box for the item Link has equipped, and where each item he can choose sits in
        // the box of items
        private static readonly Point EquippedItemAt = new(68, 48);

        // One place for each item InventorySelection can offer
        private static readonly Dictionary<SecondaryItem, Point> ChoiceAt = new()
        {
            [SecondaryItem.Boomerang] = new Point(132, 48),
            [SecondaryItem.Bomb] = new Point(156, 48),
            [SecondaryItem.Arrow] = new Point(184, 48)
        };

        // The highlight is a 16 x 16 box round the item (which is 8 wide, so it starts 4 pixels to the left),
        // drawn as a 3 x 3 corner at each of its four corners. The right and bottom corners start this far from
        // the left and top ones
        private const int CursorSize = 16;
        private const int CursorInset = 4;
        private const int CursorCornerSize = 3;
        private const int CursorFarCorner = CursorSize - CursorCornerSize;

        // On the map panel: where the map and compass pictures go (shown once Link has found them), and the
        // 8 x 8 squares of the dungeon map, one 8 x 8 tile for each room
        private static readonly Point MapItemAt = new(48, 24);
        private static readonly Point CompassAt = new(46, 66);
        private static readonly Rectangle DungeonMap = new(128, 8, 64, 64);
        private static readonly Point RoomTileSize = new(8, 8);

        // The panel has a checkerboard where the dungeon map goes, which is covered with the colour of the map's paper
        private static readonly Color PaperColor = new(252, 152, 56);

        // The room Link is in is marked with a small pale blue square
        private static readonly Rectangle RoomMarker = new(2, 2, 4, 4);
        private static readonly Color RoomMarkerColor = new(196, 212, 252);

        private readonly ISprite inventoryPanel = HudSpriteFactory.Instance.CreateInventoryPanelSprite();
        private readonly ISprite mapPanel = HudSpriteFactory.Instance.CreateMapPanelSprite();
        private readonly ItemIcons itemIcons = new();
        private readonly ISprite mapIcon = ItemSpriteFactory.Instance.CreateMapSprite();
        private readonly ISprite compassIcon = ItemSpriteFactory.Instance.CreateCompassSprite();

        // The four corners of the highlight, each with where it goes from the top-left one
        private readonly (ISprite Sprite, Point Offset)[] cursorCorners =
        [
            (HudSpriteFactory.Instance.CreateCursorCornerSprite(top: true, left: true), Point.Zero),
            (HudSpriteFactory.Instance.CreateCursorCornerSprite(top: true, left: false), new Point(CursorFarCorner, 0)),
            (HudSpriteFactory.Instance.CreateCursorCornerSprite(top: false, left: true), new Point(0, CursorFarCorner)),
            (HudSpriteFactory.Instance.CreateCursorCornerSprite(top: false, left: false), new Point(CursorFarCorner, CursorFarCorner))
        ];

        // How a room looks on the map depends on which of its walls have a doorway (up, down, left, right). That can
        // change, when a cracked wall is blown open, so tiles are kept by doorways rather than by room, each made once
        private readonly Dictionary<(bool Up, bool Down, bool Left, bool Right), ISprite> roomTiles = [];

        public void Draw(SpriteBatch spriteBatch)
        {
            inventoryPanel.Draw(spriteBatch, InventoryPanelAt);
            mapPanel.Draw(spriteBatch, MapPanelAt);
            SheetPixels.Fill(spriteBatch, MapPanelAt, DungeonMap, PaperColor);

            DrawItems(spriteBatch);
            DrawMapAndCompass(spriteBatch);
            DrawDungeonMap(spriteBatch);

            hud.Draw(spriteBatch, HudAt);
        }

        // The equipped item in its own box, then every item Link has found, each in its own place, with the
        // highlight on one of them. With none found the boxes are empty and there is no highlight
        private void DrawItems(SpriteBatch spriteBatch)
        {
            itemIcons.Draw(spriteBatch, link.EquippedItem, link.Inventory, SheetPixels.ToScreen(InventoryPanelAt, EquippedItemAt));

            foreach (SecondaryItem item in selection.Choices)
                itemIcons.For(item, link.Inventory).Draw(spriteBatch, SheetPixels.ToScreen(InventoryPanelAt, ChoiceAt[item]));

            if (selection.Highlighted is not SecondaryItem highlighted) return;

            Point itemAt = ChoiceAt[highlighted];
            Point cursorAt = new(itemAt.X - CursorInset, itemAt.Y);
            foreach ((ISprite sprite, Point offset) in cursorCorners)
                sprite.Draw(spriteBatch, SheetPixels.ToScreen(InventoryPanelAt, cursorAt + offset));
        }

        private void DrawMapAndCompass(SpriteBatch spriteBatch)
        {
            if (link.Inventory.HasMap)
                mapIcon.Draw(spriteBatch, SheetPixels.ToScreen(MapPanelAt, MapItemAt));

            if (link.Inventory.HasCompass)
                compassIcon.Draw(spriteBatch, SheetPixels.ToScreen(MapPanelAt, CompassAt));
        }

        // Only the rooms Link has been in are on the map, each showing where its doorways are, and the one he is in is marked
        private void DrawDungeonMap(SpriteBatch spriteBatch)
        {
            foreach (Room room in rooms.AllRooms)
            {
                if (room.Visited && room.MapPosition is Point cell)
                    TileFor(room).Draw(spriteBatch, SheetPixels.ToScreen(MapPanelAt, TileAt(cell)));
            }

            if (rooms.CurrentRoom.MapPosition is Point here)
                SheetPixels.FillMarker(spriteBatch, MapPanelAt, TileAt(here), RoomMarker, RoomMarkerColor);
        }

        private ISprite TileFor(Room room)
        {
            (bool Up, bool Down, bool Left, bool Right) doorways = (room.HasDoorway(Direction.Up), room.HasDoorway(Direction.Down),
                room.HasDoorway(Direction.Left), room.HasDoorway(Direction.Right));
            if (!roomTiles.TryGetValue(doorways, out ISprite tile))
            {
                tile = HudSpriteFactory.Instance.CreateDungeonRoomSprite(doorways.Up, doorways.Down, doorways.Left, doorways.Right);
                roomTiles[doorways] = tile;
            }

            return tile;
        }

        private static Point TileAt(Point cell)
        {
            return SheetPixels.MapRoomAt(DungeonMap.Location, cell, RoomTileSize);
        }
    }
}
