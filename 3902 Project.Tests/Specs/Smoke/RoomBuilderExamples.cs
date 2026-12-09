using System.IO;
using Audio;
using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Rooms;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Smoke
{
    // Examples of building rooms from room-file lines: on their own (RoomBuilder), and as a room of a whole game
    // (TestGame.InRoom)
    public sealed class RoomBuilderExamples
    {
        // Floor tiles, as in the room files
        private const float StalfosColumn = 5;
        private const float StalfosRow = 3;

        // Most enemies' hitboxes are 12 sheet pixels square, 2 in from the edges of their tile
        private const int HitboxInset = 8; // pixels
        private const int HitboxSize = 48; // pixels

        [Fact]
        public void AnEnemysHitboxStartsOnTheTileItsLineNames()
        {
            IEnemy stalfos = RoomBuilder.Enemy("Stalfos", StalfosColumn, StalfosRow);

            Point corner = RoomLayout.TilePosition(StalfosColumn, StalfosRow).ToPoint();
            Rectangle expected = new(corner.X + HitboxInset, corner.Y + HitboxInset, HitboxSize, HitboxSize);
            Assert.Equal(expected, stalfos.Collider.GetCollider());
        }

        [Fact]
        public void AMistakeInARoomFileSaysWhichLineItIsOn()
        {
            InvalidDataException error = Assert.Throws<InvalidDataException>(
                () => RoomBuilder.Load("Door,Up,OpenDoor", "Enemy,Dragon,1,1"));

            Assert.Equal("SpecRoom.csv, line 2: 'Dragon' isn't a kind of enemy", error.Message);
        }

        [Fact]
        public void OneSwordSwingKillsAStalfosInFrontOfLink()
        {
            using TestGame game = TestGame.InRoom(RoomBuilder.Line("Enemy", "Stalfos", StalfosColumn, StalfosRow));

            game.PutLinkAt(StalfosColumn - 1, StalfosRow).Face(Direction.Right).Press(Keys.Z);

            Assert.True(game.Room.IsCleared);
            Assert.True(game.Sounds.Played(Sound.EnemyDie));
        }
    }
}
