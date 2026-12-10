using Interfaces;
using Microsoft.Xna.Framework.Input;
using Player;
using Rooms;
using Tests.Support.Probe;

namespace Tests.Support
{
    // Link striking an enemy once with one of his weapons, from the keyboard as a player would: from beside it (or,
    // for the sword's wave, from a few tiles off), facing it. He steps out of its way as soon as the blow is struck,
    // and each returns once the blow is over: the swing or spin finished, the arrow or wave gone, the boomerang
    // caught, the bomb's smoke cleared. Whether it landed is for the caller to hear (see EnemiesFights)
    internal static class EnemiesWeapons
    {
        public const string Sword = "Sword";
        public const string SwordWave = "SwordWave";
        public const string Spin = "Spin";
        public const string Arrow = "Arrow";
        public const string Bomb = "Bomb";
        public const string Boomerang = "Boomerang";
        public const string MagicBoomerang = "MagicBoomerang";

        // Long enough to swing the sword and then charge it (0.2 + 0.7 seconds), with a little to spare
        private const int ChargeFrames = 60;

        // How long after one arrow Link can fire the next: half a second
        private const int ArrowCooldownFrames = 30;

        // Long enough for a boomerang thrown from beside an enemy to reach it
        private const int BoomerangReachFrames = 6;

        // Far longer than any blow takes, so one that never ends fails the spec
        private const int MostFrames = 900;

        // The wave starts this far from the enemy, middle to middle, out of reach of the spin that sends it
        private const float WaveTiles = 3;

        // Where Link charges his sword, and where he steps back to: away from every wall, so no Wallmaster comes
        // out for him. He charges one tile in from a side wall, as far across the room from the enemy as he can be
        private const float AwayRow = 3;
        private const float NearChargeColumn = 1;
        private const float FarChargeColumn = RoomLayout.FloorColumns - 2;
        private const float RetreatColumn = (RoomLayout.FloorColumns - 1) / 2f;

        public static TestGame Strike(this TestGame game, IEnemy enemy, string weapon, Direction side)
        {
            return weapon switch
            {
                Sword => game.PutLinkBeside(enemy, side).Tap(Keys.Z).Retreat().WaitForLinkToStand(),
                Spin => game.ChargeAwayFrom(enemy).PutLinkBeside(enemy, side).Face(Across(side)).LetGoOfSword(),
                SwordWave => game.ChargeAwayFrom(enemy).PutLinkAway(enemy, EnemiesArena.RoomierSide(enemy), WaveTiles)
                    .LetGoOfSword().StepUntil(() => game.CountLinks(SwordWave) == 0, MostFrames),
                Arrow => game.FireArrow(enemy, side),
                Bomb => game.DropBomb(enemy, side),
                Boomerang => game.ThrowBoomerang(enemy, side).WaitForBoomerang(),
                MagicBoomerang => game.GiveMagicBoomerang().ThrowBoomerang(enemy, side).WaitForBoomerang(),
                _ => throw new System.ArgumentException($"{weapon} isn't one of Link's weapons", nameof(weapon))
            };
        }

        // Thrown from beside it; Link steps back once it is on its way
        public static TestGame ThrowBoomerang(this TestGame game, IEnemy enemy, Direction side)
        {
            return game.PutLinkBeside(enemy, side).Tap(Keys.D2).Retreat();
        }

        // Until the boomerang is back in Link's hand
        public static TestGame WaitForBoomerang(this TestGame game)
        {
            return game.StepUntil(() => game.CountLinks(Boomerang) == 0, MostFrames);
        }

        // Swings the sword and keeps the key down until he is charged, facing up, as far across the room from the
        // enemy as he can be, so the swing can't reach it
        public static TestGame ChargeAwayFrom(this TestGame game, IEnemy enemy)
        {
            bool enemyOnLeft = EnemiesProbe.HitboxOf(enemy).Center.X < RoomLayout.FloorBounds.Center.X;
            game.PutLinkAt(enemyOnLeft ? FarChargeColumn : NearChargeColumn, AwayRow).Face(Direction.Up);
            return game.Hold(Keys.Z).Step(ChargeFrames);
        }

        public static TestGame WaitForLinkToStand(this TestGame game)
        {
            return game.StepUntil(() => game.LinkState == "Standing", MostFrames);
        }

        // Out of reach in the middle of the room, away from the walls a Wallmaster comes out of
        public static TestGame Retreat(this TestGame game)
        {
            return game.PutLinkAt(RetreatColumn, AwayRow);
        }

        // The key down for one frame, then up
        private static TestGame Tap(this TestGame game, Keys key)
        {
            return game.Hold(key).Step().Release(key);
        }

        // Letting go of a charged sword: the spin, and the wave
        private static TestGame LetGoOfSword(this TestGame game)
        {
            return game.Release(Keys.Z).Step().Retreat().WaitForLinkToStand();
        }

        private static TestGame FireArrow(this TestGame game, IEnemy enemy, Direction side)
        {
            int fired = game.PutLinkBeside(enemy, side).Tap(Keys.D1).Retreat().Frame;
            return game.StepUntil(() => game.CountLinks(Arrow) == 0 && game.Frame - fired >= ArrowCooldownFrames, MostFrames);
        }

        // An enemy the boomerang only stuns is stunned first, so it is still there when the bomb goes off a second
        // later; Link puts the bomb down beside it and gets out of the blast
        private static TestGame DropBomb(this TestGame game, IEnemy enemy, Direction side)
        {
            if (Labels.Of(enemy) is not ("Gel" or "Keese"))
                game.ThrowBoomerang(enemy, side).Step(BoomerangReachFrames);

            game.GiveBombs(1).PutLinkBeside(enemy, side).Tap(Keys.D3).Retreat();
            return game.StepUntil(() => game.CountLinks(Bomb) == 0 && game.CountLinks(Boomerang) == 0, MostFrames);
        }

        // Facing along the wall beside him, so the sword's wave flies off past the enemy
        private static Direction Across(Direction side) => side is Direction.Left or Direction.Right ? Direction.Up : Direction.Left;
    }
}
