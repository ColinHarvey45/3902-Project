using Audio;
using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Rooms;

namespace Tests.Support
{
    // Fighting one enemy as a player would: waiting until it can be hurt again (and, for a Wallmaster, standing by
    // a wall until one comes out), then striking from behind it as it goes, and stepping back out of its way. The
    // blows that land are counted by the sounds the enemy makes, one for each: hurt, or killed
    internal static class EnemiesFights
    {
        // More than any enemy needs of any weapon, so an enemy that won't die fails the spec
        private const int MostStrikes = 30;

        // Far longer than any enemy takes to stop flashing, or a Wallmaster to come out of the wall
        private const int MostFramesToWait = 900;

        // Far more than a boomerang thrown from beside an enemy takes to reach it
        private const int MostFramesToReach = 30;

        // By the middle of the bottom wall, where a Wallmaster comes out for Link
        private const float LureColumn = (RoomLayout.FloorColumns - 1) / 2f;
        private const float LureRow = RoomLayout.FloorRows - 1;

        // Between the edge of Link's tile and his hitbox
        private const int LinkInset = 8; // pixels

        // Strikes enemy with weapon until it is gone from the room; how many blows hurt or killed it
        public static int HitsToKill(this TestGame game, IEnemy enemy, string weapon)
        {
            int mark = game.Sounds.Mark();
            string room = game.Room.Name;
            for (int strikes = 0; game.IsInRoom(enemy); strikes++)
            {
                if (strikes == MostStrikes)
                    throw new System.InvalidOperationException($"Still alive after {MostStrikes} strikes");

                game.StrikeWhenHittable(enemy, weapon);
                if (game.Room.Name != room)
                    throw new System.InvalidOperationException("Link was carried out of the room mid-fight");
            }

            return HitsHeardSince(game, mark);
        }

        // One blow once the enemy can be hurt, from behind it; how many hits it made the enemy cry out (0 or 1)
        public static int StrikeWhenHittable(this TestGame game, IEnemy enemy, string weapon)
        {
            Vector2 motion = game.WaitUntilHittable(enemy);
            int mark = game.Sounds.Mark();
            game.SetHearts(game.Link.MaxHealth).Strike(enemy, weapon, SideBehind(enemy, motion));
            return HitsHeardSince(game, mark);
        }

        // Steps until enemy isn't flashing and is all on the floor (out of the wall, for a Wallmaster, which Link
        // stands by a wall to bring out); returns how far it moved in the last frame. One moving up or down is
        // watched for a frame more: a Wallmaster just out of the wall turns to creep along it
        public static Vector2 WaitUntilHittable(this TestGame game, IEnemy enemy)
        {
            while (true)
            {
                if (EnemiesProbe.IsHidden(enemy))
                    game.PutLinkAt(LureColumn, LureRow);

                game.StepUntil(() => IsHittable(enemy), MostFramesToWait);
                Vector2 motion = MotionOverAFrame(game, enemy);
                if (motion.X == 0 && motion.Y != 0)
                    motion = MotionOverAFrame(game, enemy);

                if (IsHittable(enemy))
                    return motion;
            }
        }

        private static bool IsHittable(IEnemy enemy) =>
            !EnemiesProbe.IsFlashing(enemy) && EnemiesArena.IsOnFloor(enemy);

        private static Vector2 MotionOverAFrame(TestGame game, IEnemy enemy)
        {
            Vector2 before = EnemiesProbe.PositionOf(enemy);
            game.Step();
            return EnemiesProbe.PositionOf(enemy) - before;
        }

        // One swing of the sword from behind it as soon as it can be hurt, the key down for just the frame the blow
        // lands in, and Link straight back out of its way; the frame the blow landed in is the last one run
        public static TestGame SwingAt(this TestGame game, IEnemy enemy)
        {
            Vector2 motion = game.WaitUntilHittable(enemy);
            return game.PutLinkBeside(enemy, SideBehind(enemy, motion))
                .Hold(Keys.Z).Step().Release(Keys.Z).RetreatFrom(enemy);
        }

        // Throws Link's boomerang (the magic one, if magic) from behind the enemy as soon as it can be hurt, and runs
        // frames until it reaches it; the frame it hits in is the last one run
        public static IEnemy BoomerangReaches(this TestGame game, IEnemy enemy, bool magic)
        {
            if (magic)
                game.GiveMagicBoomerang();

            Vector2 motion = game.WaitUntilHittable(enemy);
            game.ThrowBoomerang(enemy, SideBehind(enemy, motion))
                .StepUntil(() => game.LinksBoomerang().Intersects(EnemiesProbe.HitboxOf(enemy)), MostFramesToReach);
            return enemy;
        }

        // Every hurt or dying cry an enemy has made since mark
        public static int HitsHeardSince(TestGame game, int mark)
        {
            return game.Sounds.CountPlayedSince(mark, Sound.EnemyHit)
                + game.Sounds.CountPlayedSince(mark, Sound.BossHit)
                + game.Sounds.CountPlayedSince(mark, Sound.EnemyDie);
        }

        // The side of it (left or right) it is moving away from, so it can't walk into Link before his blow lands;
        // the other side if Link wouldn't fit on the floor there
        public static Direction SideBehind(IEnemy enemy, Vector2 motion)
        {
            Direction side = motion.X > 0 ? Direction.Left
                : motion.X < 0 ? Direction.Right
                : EnemiesArena.RoomierSide(enemy);

            return FitsBeside(enemy, side) ? side : side.Opposite();
        }

        private static bool FitsBeside(IEnemy enemy, Direction side)
        {
            Rectangle box = EnemiesProbe.HitboxOf(enemy);
            float x = side == Direction.Left
                ? box.Left - EnemiesArena.Gap - RoomLayout.TileSize + LinkInset
                : box.Right + EnemiesArena.Gap - LinkInset;
            return EnemiesArena.FitsOnFloor(new Vector2(x, RoomLayout.FloorBounds.Top));
        }
    }
}
