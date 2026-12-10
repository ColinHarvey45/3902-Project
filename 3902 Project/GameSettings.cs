namespace CSE_3902_Project
{
    // Gameplay numbers that more than one class needs. Numbers only one class uses are named constants in that class
    internal static class GameSettings
    {
        // How fast Link walks, and how fast he steps sideways round a corner he has caught (see MovementCollisions)
        public const float LinkWalkSpeed = 3f; // pixels per frame

        // How much health a hit from Link's sword takes off an enemy; his sword's wave does the same
        public const int SwordDamage = 1;

        // The most hearts Link can have, which is also how many heart slots the HUD shows
        public const int MostHearts = 6;

        // Random chances are given as a percentage, out of this many
        public const int Percent = 100;
    }
}
