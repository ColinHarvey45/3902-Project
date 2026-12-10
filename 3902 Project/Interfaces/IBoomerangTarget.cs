using Microsoft.Xna.Framework;

namespace Interfaces
{
    // An enemy the boomerang does something to; it just bounces off the rest (Aquamentus)
    internal interface IBoomerangTarget : IDamageable
    {

        // What the boomerang does: stops most enemies in their tracks for a moment, and kills the smallest
        public void Stun();

        // What the magic boomerang does: the same as the boomerang, except to the tougher enemies (Goriya and
        // Stalfos), which it hurts instead, taking off half their full health rounded up: a second hit kills a
        // Goriya, and a Stalfos dies to the first. hitFrom is where it hit from
        public void HitByMagicBoomerang(Vector2 hitFrom);

    }
}
