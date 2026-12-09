using System;
using System.Collections.Generic;
using Enemies.Bosses;
using Enemies.Hoppers;
using Enemies.Traps;
using Enemies.Wanderers;
using Environment;
using GameStates;
using Items;
using Npcs;
using Player.States;
using Projectiles;

namespace Tests.Support.Probe
{
    // The one place the tests name the game's classes: every kind of thing a snapshot (or a spec) can show, and the
    // fixed label it is shown as. The labels never change, so when the refactor renames or moves a class only its
    // typeof here changes, and every snapshot and digest stays the same. A kind that isn't listed stops the snapshot
    // with an error, so nothing new slips by unrecorded
    internal static class Labels
    {
        private static readonly Dictionary<Type, string> ByType = new()
        {
            // Game states
            [typeof(PlayingState)] = "Playing",
            [typeof(PausedState)] = "Paused",
            [typeof(ItemSelectionState)] = "ItemSelection",
            [typeof(RoomTransitionState)] = "RoomTransition",
            [typeof(GameOverState)] = "GameOver",
            [typeof(WinState)] = "Win",

            // What Link is doing, and whether he is flashing from a hit
            [typeof(LinkStandingState)] = "Standing",
            [typeof(LinkWalkingState)] = "Walking",
            [typeof(LinkAttackingState)] = "Attacking",
            [typeof(LinkChargingState)] = "Charging",
            [typeof(LinkSpinningState)] = "Spinning",
            [typeof(LinkHeldState)] = "Held",
            [typeof(LinkHealthyState)] = "Healthy",
            [typeof(LinkDamagedState)] = "Damaged",

            // Enemies, and the Old Man
            [typeof(Stalfos)] = "Stalfos",
            [typeof(Keese)] = "Keese",
            [typeof(Goriya)] = "Goriya",
            [typeof(BlueGoriya)] = "BlueGoriya",
            [typeof(Wallmaster)] = "Wallmaster",
            [typeof(Gel)] = "Gel",
            [typeof(Zol)] = "Zol",
            [typeof(BladeTrap)] = "BladeTrap",
            [typeof(Aquamentus)] = "Aquamentus",
            [typeof(OldMan)] = "OldMan",

            // Everything that flies (or sits and blows up)
            [typeof(SwordSwing)] = "SwordSwing",
            [typeof(SpinSwing)] = "SpinSwing",
            [typeof(SwordWave)] = "SwordWave",
            [typeof(Arrow)] = "Arrow",
            [typeof(Boomerang)] = "Boomerang",
            [typeof(Bomb)] = "Bomb",
            [typeof(Fireball)] = "Fireball",

            // Items
            [typeof(Heart)] = "Heart",
            [typeof(HeartContainer)] = "HeartContainer",
            [typeof(Rupee)] = "Rupee",
            [typeof(TriforcePiece)] = "TriforcePiece",
            [typeof(Fairy)] = "Fairy",
            [typeof(Key)] = "Key",
            [typeof(Map)] = "Map",
            [typeof(Compass)] = "Compass",
            [typeof(Bow)] = "Bow",
            [typeof(BoomerangItem)] = "BoomerangItem",
            [typeof(MagicBoomerangItem)] = "MagicBoomerangItem",
            [typeof(BombItem)] = "BombItem",
            [typeof(Clock)] = "Clock",

            // Blocks and tiles
            [typeof(SquareBlock)] = "SquareBlock",
            [typeof(PushableBlock)] = "PushableBlock",
            [typeof(FishStatue)] = "FishStatue",
            [typeof(DragonStatue)] = "DragonStatue",
            [typeof(BlueGap)] = "BlueGap",
            [typeof(FloorTile)] = "FloorTile",
            [typeof(BlackTile)] = "BlackTile",
            [typeof(SandTile)] = "SandTile",
            [typeof(Stairs)] = "Stairs",
            [typeof(WhiteBrick)] = "WhiteBrick",
            [typeof(Ladder)] = "Ladder",
            [typeof(FireBlock)] = "FireBlock",

            // Doors, and the plain wall piece that fills a gap with no door
            [typeof(OpenDoor)] = "OpenDoor",
            [typeof(KeyholeLockedDoor)] = "KeyholeLockedDoor",
            [typeof(DiamondLockedDoor)] = "DiamondLockedDoor",
            [typeof(BombableWall)] = "BombableWall",
            [typeof(BombedWallOpening)] = "BombedWallOpening",
            [typeof(Wall)] = "Wall"
        };

        // True if objects of that exact class have a label
        public static bool Knows(Type kind)
        {
            return ByType.ContainsKey(kind);
        }

        // The label of thing's own class
        public static string Of(object thing)
        {
            ArgumentNullException.ThrowIfNull(thing);

            return ByType.TryGetValue(thing.GetType(), out string label)
                ? label
                : throw new KeyNotFoundException($"The probe has no label for {thing.GetType().FullName}: add it to Labels");
        }
    }
}
