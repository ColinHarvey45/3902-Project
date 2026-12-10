using System.Collections.Generic;
using System.Linq;
using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Player;
using Sprites;

namespace Rooms
{
    // One screen of the dungeon: its walls and floor, and the blocks, doors, items, NPCs and enemies in it.
    // Only the room Link is in gets updated and drawn. name is the room's file name, e.g. Room01_Entrance
    internal sealed class Room
    {
        private readonly ISprite walls = BlockSpriteFactory.Instance.CreateRoomWallsSprite();
        private readonly ISprite floor = BlockSpriteFactory.Instance.CreateRoomFloorSprite();

        // False for rooms like the underground passage, whose walls are blocks listed in the room's file
        private bool hasDungeonWalls = true;

        // The dungeon map in the HUD is this many rooms across and down
        public const int MapColumns = 8;
        public const int MapRows = 8;

        private readonly List<IBlock> blocks = [];
        private readonly List<IItem> items = [];
        private readonly List<INpc> npcs = [];
        private readonly List<IEnemy> enemies = [];
        private readonly List<Warp> warps = [];

        private readonly RoomDoors doors = new();
        private readonly RoomAppearance appearance = new();
        private readonly RoomDrops drops;

        public Room(string name)
        {
            Name = name;
            drops = new RoomDrops(NearestClearSpot);
        }

        // Where the room is on the dungeon map in the HUD (column and row, counted from 0), or null for
        // a room that isn't on it, like the test room and the underground passage
        public Point? MapPosition { get; private set; }

        // True for a room seen from the side, like the underground passage (see SideView)
        public bool IsSideView { get; private set; }

        public void ViewFromTheSide() => IsSideView = true;

        // True once Link has been in the room, which is when it appears on the inventory screen's map
        public bool Visited { get; private set; }

        private bool IsAppearing => appearance.IsAppearing;

        // A block that appears with the enemies (one of the Old Man's fires) is left out until the smoke clears
        private bool IsStillAppearing(IBlock block) => IsAppearing && block is IAppearsOnEntry;

        public string Name { get; }

        public IReadOnlyList<IBlock> Blocks => blocks;
        public IReadOnlyList<IItem> Items => items;
        public IReadOnlyList<Warp> Warps => warps;

        // While they are appearing, nothing can touch the enemies or NPCs, so there are none to collide with
        public IReadOnlyList<INpc> Npcs => IsAppearing ? [] : npcs;
        public IReadOnlyList<IEnemy> Enemies => IsAppearing ? [] : enemies;

        // The solid parts of the room's walls, which nothing can walk or fly into, and the strips just
        // outside the room. A room without the usual walls has only the strips; its blocks are its walls
        public IReadOnlyList<Rectangle> Walls => hasDungeonWalls ? RoomLayout.WallsAndOutside : RoomLayout.Outside;

        public void SetMapPosition(int column, int row) => MapPosition = new Point(column, row);

        // Link has just come in: through a doorway, down the stairs, by a jump, or at the start. Every enemy still
        // alive in the room, the Old Man and his fires appear in a puff of smoke (see RoomAppearance)
        public void Enter()
        {
            Visited = true;
            appearance.Start(enemies, npcs, blocks);
        }

        // Link is leaving: whatever had hold of him lets go, so it can't carry him off when he comes back
        public void Leave()
        {
            foreach (ILinkGrabber grabber in enemies.OfType<ILinkGrabber>())
                grabber.Release();

            appearance.Stop();
        }

        // Doors are blocks too: each one fills the gap in one of the walls. isDoorway is false for a plain wall
        public void AddDoor(Direction side, IBlock door, bool isDoorway)
        {
            blocks.Add(door);
            doors.Add(side, door, isDoorway);
        }

        public IBlock DoorOn(Direction side) => doors.On(side);
        public bool HasDoorway(Direction side) => doors.HasDoorway(side);
        public void OpenTheOtherSide(Direction side, IBlock otherSide) => doors.OpenTheOtherSide(side, otherSide);

        public void AddBlock(IBlock block) => blocks.Add(block);
        public void AddItem(IItem item) => items.Add(item);
        public void AddNpc(INpc npc) => npcs.Add(npc);
        public void AddEnemy(IEnemy enemy) => enemies.Add(enemy);
        public void AddWarp(Warp warp) => warps.Add(warp);
        public void AddReward(IItem item) => drops.AddReward(item);

        // enemy carries item until it dies
        public void GiveItemTo(IEnemy enemy, IItem item) => drops.GiveItemTo(enemy, item);

        // True once every enemy that can be killed is dead (Blade Traps can't be, so they don't count)
        public bool IsCleared => !enemies.Any(enemy => enemy is IDamageable);

        // Leaves out the usual teal walls and floor, so the room is just black behind its own blocks
        public void RemoveDungeonWalls() => hasDungeonWalls = false;

        // An item Link has picked up is gone from the room for good
        public void RemoveItem(IItem item) => items.Remove(item);

        // Enemies that have died disappear from the room for good, leaving something behind (see RoomDrops); a Zol
        // that split leaves its two Gels instead
        public void RemoveDeadEnemies()
        {
            foreach (IEnemy enemy in enemies.FindAll(enemy => enemy is IDamageable { IsDead: true }))
            {
                enemies.Remove(enemy);

                if (enemy is ISplittingEnemy { Pieces.Count: > 0 } splitEnemy)
                    enemies.AddRange(splitEnemy.Pieces);
                else
                    drops.LeaveBehind(enemy);
            }
        }

        // See ClearSpotSearch
        public Vector2 NearestClearSpot(Vector2 middle, Point size) => new ClearSpotSearch(middle, size, Walls, blocks).Run();

        // Lets everything that reacts to Link (like the Blade Traps) see where he is
        public void ShowLinkToWatchers(Rectangle link)
        {
            foreach (ILinkWatcher watcher in Enemies.OfType<ILinkWatcher>().Concat(blocks.OfType<ILinkWatcher>()))
                watcher.Watch(link);
        }

        public void Update(GameTime gameTime)
        {
            foreach (IBlock block in blocks.Where(block => !IsStillAppearing(block)))
                block.Update(gameTime);

            foreach (IItem item in items)
                item.Update(gameTime);

            // The enemies and NPCs wait where they are until the smoke they appear from has cleared
            if (IsAppearing)
                appearance.Update(gameTime, blocks.OfType<IAppearsOnEntry>().Concat(npcs.OfType<IAppearsOnEntry>()));
            else
                UpdateCharacters(gameTime);

            drops.Update(gameTime, items, IsCleared);

            if (ShuttersShouldOpen)
                doors.OpenShutters();
        }

        private void UpdateCharacters(GameTime gameTime)
        {
            HidingEnemies.LetOut(enemies);

            foreach (INpc npc in npcs)
                npc.Update(gameTime);

            foreach (IEnemy enemy in enemies)
                enemy.Update(gameTime);

            drops.MoveCarriedItems();
        }

        // As in the NES, a room with a block to push opens its shutters once the block has been pushed; any other
        // room opens them once it is cleared
        private bool ShuttersShouldOpen =>
            blocks.Find(block => block is IPushableBlock) is IPushableBlock pushable ? pushable.HasMoved : IsCleared;

        // As in the NES, a shutter Link comes in by opens to let him through, and shuts behind him once he is in
        // (see RoomTransitionState), unless the room is ready to open it anyway. True if the shutter on side opened
        public bool OpenShutterFor(Direction side) => doors.OpenShutterOn(side);

        public void ShutBehindLink(Direction side) => doors.ShutShutterOn(side, stayOpen: ShuttersShouldOpen);

        // Back to front: the room as it is while it scrolls in, then the fires, NPCs and enemies (or the smoke they
        // are appearing from), then the bursts where enemies died
        public void Draw(SpriteBatch spriteBatch)
        {
            DrawEmpty(spriteBatch);

            if (IsAppearing)
                appearance.Draw(spriteBatch);
            else
                DrawCharacters(spriteBatch);

            drops.Draw(spriteBatch);
        }

        private void DrawCharacters(SpriteBatch spriteBatch)
        {
            foreach (IBlock block in blocks.Where(block => block is IAppearsOnEntry))
                block.Draw(spriteBatch);

            foreach (INpc npc in npcs)
                npc.Draw(spriteBatch);

            foreach (IEnemy enemy in enemies)
                enemy.Draw(spriteBatch);
        }

        // As in the NES, a room slides by empty while the screen scrolls (see RoomTransitionState): walls and floor,
        // blocks, doors and items, but none of the enemies, the Old Man or his fires, which appear once Link is in
        public void DrawEmpty(SpriteBatch spriteBatch)
        {
            if (hasDungeonWalls)
            {
                walls.Draw(spriteBatch, RoomLayout.Origin);
                floor.Draw(spriteBatch, RoomLayout.FloorOrigin);
            }

            foreach (IBlock block in blocks.Where(block => block is not IAppearsOnEntry))
                block.Draw(spriteBatch);

            foreach (IItem item in items)
                item.Draw(spriteBatch);
        }

        public void DrawArches(SpriteBatch spriteBatch) => doors.DrawArches(spriteBatch);
    }
}
