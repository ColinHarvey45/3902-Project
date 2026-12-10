namespace Enemies.Hoppers
{
    // How a hopping enemy hops: Speed in pixels per frame, HopTime how long one hop lasts, and each rest a random
    // time between ShortestRest and LongestRest (all three in seconds)
    internal sealed record HopStyle(float Speed, float HopTime, float ShortestRest, float LongestRest);
}
