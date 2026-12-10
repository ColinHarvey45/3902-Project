using System.Collections.Generic;
using System.Linq;
using Interfaces;

namespace Rooms
{
    // The enemies in a room that hide in the walls (Wallmasters)
    internal static class HidingEnemies
    {
        // As in the NES, only one is out at a time
        private const int OutAtOnce = 1;

        // Lets those ready to come out do so, as long as not too many are out already
        public static void LetOut(IReadOnlyList<IEnemy> enemies)
        {
            int outNow = enemies.Count(enemy => enemy is IHidingEnemy { IsHidden: false });

            foreach (IHidingEnemy hiding in enemies.OfType<IHidingEnemy>().Where(each => each.IsReadyToComeOut))
            {
                if (outNow >= OutAtOnce)
                    return;

                hiding.ComeOut();
                outNow++;
            }
        }
    }
}
