using System;
using System.Collections.Generic;
using Enemies.Bosses;
using Enemies.Hoppers;
using Enemies.Traps;
using Enemies.Wanderers;
using Environment;
using Interfaces;
using Items;
using Microsoft.Xna.Framework;
using Npcs;
using Player;
using Projectiles;

namespace Rooms
{
    // What each kind named in a room file is, by class name (see RoomLoader). projectiles is where Goriya, Aquamentus
    // and the Old Man's fires put what they throw, breathe and shoot, so the blocks and enemies belong to one loader;
    // doors, NPCs and items need nothing, so those tables are shared
    internal sealed class RoomObjectKinds(ProjectileManager projectiles)
    {
        public static readonly IReadOnlyDictionary<string, Func<Direction, IBlock>> Doors = new Dictionary<string, Func<Direction, IBlock>>
        {
            [nameof(OpenDoor)] = side => new OpenDoor(side),
            [nameof(KeyholeLockedDoor)] = side => new KeyholeLockedDoor(side),
            [nameof(DiamondLockedDoor)] = side => new DiamondLockedDoor(side),
            [nameof(BombedWallOpening)] = side => new BombedWallOpening(side),
            [nameof(BombableWall)] = side => new BombableWall(side),
            [nameof(Wall)] = side => new Wall(side)
        };

        public IReadOnlyDictionary<string, Func<Vector2, IBlock>> Blocks { get; } = new Dictionary<string, Func<Vector2, IBlock>>
        {
            [nameof(SquareBlock)] = position => new SquareBlock(position),
            [nameof(FishStatue)] = position => new FishStatue(position),
            [nameof(DragonStatue)] = position => new DragonStatue(position),
            [nameof(BlueGap)] = position => new BlueGap(position),
            [nameof(FloorTile)] = position => new FloorTile(position),
            [nameof(BlackTile)] = position => new BlackTile(position),
            [nameof(SandTile)] = position => new SandTile(position),
            [nameof(Stairs)] = position => new Stairs(position),
            [nameof(WhiteBrick)] = position => new WhiteBrick(position),
            [nameof(Ladder)] = position => new Ladder(position),
            [nameof(FireBlock)] = position => new FireBlock(position, projectiles)
        };

        public IReadOnlyDictionary<string, Func<Vector2, IEnemy>> Enemies { get; } = new Dictionary<string, Func<Vector2, IEnemy>>
        {
            [nameof(Stalfos)] = position => new Stalfos(position),
            [nameof(Zol)] = position => new Zol(position),
            [nameof(Gel)] = position => new Gel(position),
            [nameof(Keese)] = position => new Keese(position),
            [nameof(Goriya)] = position => new Goriya(position, projectiles),
            [nameof(BlueGoriya)] = position => new BlueGoriya(position, projectiles),
            [nameof(Wallmaster)] = position => new Wallmaster(position),
            [nameof(BladeTrap)] = position => new BladeTrap(position),
            [nameof(Aquamentus)] = position => new Aquamentus(position, projectiles)
        };

        public static readonly IReadOnlyDictionary<string, Func<Vector2, INpc>> Npcs = new Dictionary<string, Func<Vector2, INpc>>
        {
            [nameof(OldMan)] = position => new OldMan(position)
        };

        public static readonly IReadOnlyDictionary<string, Func<Vector2, IItem>> Items = new Dictionary<string, Func<Vector2, IItem>>
        {
            [nameof(Heart)] = position => new Heart(position),
            [nameof(HeartContainer)] = position => new HeartContainer(position),
            [nameof(Rupee)] = position => new Rupee(position),
            [nameof(TriforcePiece)] = position => new TriforcePiece(position),
            [nameof(Fairy)] = position => new Fairy(position),
            [nameof(Key)] = position => new Key(position),
            [nameof(Map)] = position => new Map(position),
            [nameof(Compass)] = position => new Compass(position),
            [nameof(Bow)] = position => new Bow(position),
            [nameof(BoomerangItem)] = position => new BoomerangItem(position),
            [nameof(MagicBoomerangItem)] = position => new MagicBoomerangItem(position),
            [nameof(BombItem)] = position => new BombItem(position),
            [nameof(Clock)] = position => new Clock(position)
        };
    }
}
