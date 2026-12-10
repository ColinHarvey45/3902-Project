using CSE_3902_Project;
using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Rooms;
using Sprites;
using System;
using System.Globalization;
using System.Linq;

namespace UI
{
    internal sealed class Hud
    {
        private const int Scale = (int)Sprite.Scale;

        // The frame is 256 x 56 sheet pixels: as wide as a dungeon room, and the room goes underneath
        public const int Height = 56 * Scale;

        private const int GlyphSize = 8;

        // The counters are an X and two digits; the stand-ins in the frame have room for no more
        private const int MaxCountShown = 99;

        // The frame has stand-ins for two rows of 8 hearts; Link's hearts go in one row along the bottom one
        private const int StandInHeartRows = 2;
        private const int StandInHeartsPerRow = 8;

        // Where things go on the frame
        private static readonly Point LevelLabelAt = new(16, 8);
        private static readonly Point LevelNumberAt = new(LevelLabelAt.X + 6 * GlyphSize, LevelLabelAt.Y);
        private static readonly Point MapAt = new(16, 16);
        private static readonly Point RupeeCounterAt = new(96, 16);
        private static readonly Point KeyCounterAt = new(96, 32);
        private static readonly Point BombCounterAt = new(96, 40);
        private static readonly Point BItemAt = new(128, 24);
        private static readonly Point AItemAt = new(152, 24);
        private static readonly Point HeartsAt = new(176, 40);

        // The frame's stand-ins for the three counters, the two item pictures and the hearts, which are
        // blacked out before the real ones are drawn
        private static readonly Rectangle[] StandIns =
        [
            new(96, 16, 3 * GlyphSize, GlyphSize),
            new(96, 32, 3 * GlyphSize, GlyphSize),
            new(96, 40, 3 * GlyphSize, GlyphSize),
            new(128, 24, 8, 16),
            new(152, 24, 8, 16),
            new(176, 32, StandInHeartsPerRow * GlyphSize, StandInHeartRows * GlyphSize)
        ];

        // The map is 8 x 8 rooms; each takes 8 x 4 pixels, and the marker for the room Link is in is a small block inside it
        private static readonly Point MapRoomSize = new(8, 4);
        private static readonly Rectangle MapMarker = new(2, 0, 3, 3);
        private static readonly Color MapMarkerColor = new(252, 252, 252);

        // Once Link has the compass, a red marker the same size as his blinks on the boss's room (the NES's marks the
        // triforce's room, next door)
        private static readonly Color BossMarkerColor = new(216, 40, 0);
        private const int BossMarkerBlinkFrames = 15; // frames on, then as many off: a quarter of a second each at 60 fps

        private readonly IPlayer link;
        private readonly RoomManager rooms;
        private readonly int level;

        // Where the boss's room is on the map, or null if no room on it has a boss
        private readonly Point? bossRoom;

        // Counts the frames, round and round (see Update)
        private int blinkFrame;

        // 0 to 9
        private const int DigitCount = 10;

        private readonly ISprite frame = HudSpriteFactory.Instance.CreateFrameSprite();
        private readonly ISprite levelLabel = HudSpriteFactory.Instance.CreateLevelLabelSprite();
        private readonly ISprite multiplySign = HudSpriteFactory.Instance.CreateMultiplySignSprite();
        private readonly ISprite[] digits = new ISprite[DigitCount];
        private readonly ISprite fullHeart = HudSpriteFactory.Instance.CreateFullHeartSprite();
        private readonly ISprite emptyHeart = HudSpriteFactory.Instance.CreateEmptyHeartSprite();
        private readonly ISprite mapRoom = HudSpriteFactory.Instance.CreateMapRoomSprite();

        // The B slot shows whichever item Link has equipped, and the A slot his sword
        private readonly ItemIcons itemIcons = new();
        private readonly ISprite aItem = ItemSpriteFactory.Instance.CreateSwordSprite();

        // level is the dungeon's number, shown after "LEVEL-"
        public Hud(IPlayer link, RoomManager rooms, int level)
        {
            this.link = link;
            this.rooms = rooms;
            this.level = level;

            // Looked for now, while every room has all its enemies: once the boss dies he is gone from his room
            bossRoom = rooms.AllRooms
                .FirstOrDefault(room => room.MapPosition != null && room.Enemies.Any(enemy => enemy is IBoss))?.MapPosition;

            for (int digit = 0; digit < digits.Length; digit++)
                digits[digit] = HudSpriteFactory.Instance.CreateDigitSprite(digit);
        }

        // Called once a frame, whatever screen is showing, to time the boss marker's blinking
        public void Update()
        {
            blinkFrame = (blinkFrame + 1) % (2 * BossMarkerBlinkFrames);
        }

        // At the top of the screen
        public void Draw(SpriteBatch spriteBatch)
        {
            Draw(spriteBatch, Vector2.Zero);
        }

        // The inventory screen draws the HUD at the bottom of the screen, so it can go anywhere: origin is its
        // top-left corner
        public void Draw(SpriteBatch spriteBatch, Vector2 origin)
        {
            frame.Draw(spriteBatch, origin);

            foreach (Rectangle standIn in StandIns)
                SheetPixels.Fill(spriteBatch, origin, standIn, Color.Black);

            levelLabel.Draw(spriteBatch, SheetPixels.ToScreen(origin, LevelLabelAt));
            DrawNumber(spriteBatch, SheetPixels.ToScreen(origin, LevelNumberAt), level);

            DrawCount(spriteBatch, SheetPixels.ToScreen(origin, RupeeCounterAt), link.Inventory.Rupees);
            DrawCount(spriteBatch, SheetPixels.ToScreen(origin, KeyCounterAt), link.Inventory.Keys);
            DrawCount(spriteBatch, SheetPixels.ToScreen(origin, BombCounterAt), link.Inventory.Bombs);

            itemIcons.For(link.EquippedItem, link.Inventory).Draw(spriteBatch, SheetPixels.ToScreen(origin, BItemAt));
            // The sword is 7 pixels wide in a slot 8 wide, so it is shifted half a pixel to sit in the middle
            aItem.Draw(spriteBatch, SheetPixels.ToScreen(origin, AItemAt) + new Vector2(Scale / 2f, 0));

            DrawHearts(spriteBatch, SheetPixels.ToScreen(origin, HeartsAt));
            DrawMap(spriteBatch, origin);
        }

        // "X14": an X, then the number. at is on screen
        private void DrawCount(SpriteBatch spriteBatch, Vector2 at, int count)
        {
            multiplySign.Draw(spriteBatch, at);
            DrawNumber(spriteBatch, at + new Vector2(GlyphSize * Scale, 0), Math.Min(count, MaxCountShown));
        }

        // at is on screen
        private void DrawNumber(SpriteBatch spriteBatch, Vector2 at, int number)
        {
            string text = number.ToString(CultureInfo.InvariantCulture);
            for (int i = 0; i < text.Length; i++)
                digits[text[i] - '0'].Draw(spriteBatch, at + new Vector2(i * GlyphSize * Scale, 0));
        }

        // A slot for every heart Link could ever have, from the left: red for the ones he has, and pale for the rest,
        // whether he has lost them or not found their heart containers yet. at is on screen
        private void DrawHearts(SpriteBatch spriteBatch, Vector2 at)
        {
            for (int i = 0; i < GameSettings.MostHearts; i++)
            {
                ISprite heart = i < link.Health ? fullHeart : emptyHeart;
                heart.Draw(spriteBatch, at + new Vector2(i * GlyphSize * Scale, 0));
            }
        }

        // As in the NES, the rooms only appear once Link has found the dungeon's map, but the marker on the room he is
        // in is always there. It goes on top, so he can still see it in the boss's room
        private void DrawMap(SpriteBatch spriteBatch, Vector2 origin)
        {
            if (link.Inventory.HasMap)
                DrawMapRooms(spriteBatch, origin);

            if (link.Inventory.HasCompass && bossRoom is Point boss && blinkFrame < BossMarkerBlinkFrames)
                SheetPixels.FillMarker(spriteBatch, origin, MapRoomAt(boss), MapMarker, BossMarkerColor);

            if (rooms.CurrentRoom.MapPosition is Point here)
                SheetPixels.FillMarker(spriteBatch, origin, MapRoomAt(here), MapMarker, MapMarkerColor);
        }

        private void DrawMapRooms(SpriteBatch spriteBatch, Vector2 origin)
        {
            foreach (Room room in rooms.AllRooms)
            {
                if (room.MapPosition is Point cell)
                    mapRoom.Draw(spriteBatch, SheetPixels.ToScreen(origin, MapRoomAt(cell)));
            }
        }

        private static Point MapRoomAt(Point cell)
        {
            return SheetPixels.MapRoomAt(MapAt, cell, MapRoomSize);
        }
    }
}
