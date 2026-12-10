using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;

namespace Tests.Support
{
    // The four ways Link can face, by name (a public test can't take the game's own Direction, so theories pass its
    // name), with the step and the way back for each worked out here rather than by the game, so the specs check the
    // game against their own idea of up, down, left and right
    internal static class PlayerDirections
    {
        public static Direction Way(string name) => Enum.Parse<Direction>(name);

        // One pixel that way: down the screen is +y
        public static Vector2 Unit(Direction way) => way switch
        {
            Direction.Up => new Vector2(0, -1),
            Direction.Down => new Vector2(0, 1),
            Direction.Left => new Vector2(-1, 0),
            _ => new Vector2(1, 0)
        };

        public static Direction Back(Direction way) => way switch
        {
            Direction.Up => Direction.Down,
            Direction.Down => Direction.Up,
            Direction.Left => Direction.Right,
            _ => Direction.Left
        };

        // One pixel across the way Link is going: to the right going up or down, down the screen going left or right
        public static Vector2 Across(Direction way) => way is Direction.Up or Direction.Down
            ? Unit(Direction.Right)
            : Unit(Direction.Down);

        // The letter key (WASD) that walks him that way
        public static Keys MoveKey(Direction way) => way switch
        {
            Direction.Up => Keys.W,
            Direction.Down => Keys.S,
            Direction.Left => Keys.A,
            _ => Keys.D
        };
    }
}
